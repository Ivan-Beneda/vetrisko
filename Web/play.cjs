const test = require('node:test');
const assert = require('node:assert/strict');
const { chromium } = require('playwright');

const desktop = { width: 1280, height: 720 };
const phone = { width: 390, height: 844 };
let browser, server, origin;

test.before(async () => {
  const { serve } = await import('./serve.mjs');
  server = await serve();
  origin = 'http://127.0.0.1:' + server.address().port;
  browser = await chromium.launch({ channel: process.env.CHANNEL || 'msedge' });
});
test.after(async () => {
  await browser?.close();
  server?.close();
});

async function session(touch, run, storageState) {
  const page = await browser.newPage({
    viewport: touch ? phone : desktop,
    storageState,
    reducedMotion: touch ? 'reduce' : 'no-preference',
    isMobile: touch,
    hasTouch: touch,
    deviceScaleFactor: touch ? 2 : 1,
  });
  const errors = [];
  page.on('pageerror', err => errors.push(err.message));
  page.on('request', request => {
    const url = new URL(request.url());
    if (/^https?:$/.test(url.protocol) && (url.origin !== origin || request.method() !== 'GET'))
      errors.push(request.method() + ' ' + url.origin);
  });
  page.on('response', r => { if (r.status() >= 400) errors.push('HTTP ' + r.status()); });
  page.on('console', msg => {
    if (msg.type() === 'error' || /Exception:|SuspendError|Failed to load|shader is not supported/.test(msg.text()))
      errors.push(msg.text().slice(0, 100));
  });
  page.setDefaultTimeout(135000);
  const state = async name => {
    await page.locator('body[data-ready="true"][data-panel="' + name + '"]').waitFor({ state: 'attached' });
    await page.waitForTimeout(475);
    const rect = await page.locator('canvas').boundingBox();
    assert.ok(rect.width > 0 && rect.height > 0);
    assert.deepEqual(errors, []);
  };
  const key = async (control, name) => {
    await page.keyboard.press(control, { delay: 120 });
    await state(name);
  };
  const tap = async (x, y, name) => {
    await page.touchscreen.tap(x, y);
    await state(name);
  };
  const ready = async name => {
    await state('Cover');
    assert.match(await page.locator('#valley-news').innerText(), name);
  };
  try {
    await page.goto(origin + '/?lang=' + (touch ? 'en&story=1' : 'sk'), {waitUntil:'domcontentloaded'});
    if (storageState) await ready(touch ? /Continue/ : /Pokračovať/);
    else await ready(touch ? /New journey/ : /Nová cesta/);
    const body = page.locator('body');
    assert.equal(await body.getAttribute('data-controls'), touch ? 'touch' : 'keyboard');
    if (!storageState) assert.equal(await body.getAttribute('data-motion'), touch ? 'reduced' : 'full');
    assert.equal(await page.locator('html').getAttribute('lang'), touch ? 'en' : 'sk');
    await run({ page, state, key, tap, ready });
    assert.deepEqual(errors, []);
  } finally { await page.close(); }
}

test('Slovak, keyboard, real player save and browser restart within this storage partition', async () => {
  await session(false, async ({ page, state, key, ready }) => {
    await key('Enter','Walk');
    await page.keyboard.down('w');
    await page.waitForTimeout(1200);
    await page.keyboard.up('w');
    await key('p','Pause');
    await page.waitForTimeout(1200);
    await page.reload({ waitUntil:'domcontentloaded' });
    await ready(/Pokračovať/);
    await key('Enter','Walk');
    for (const [shortcut, expected] of [['i','Bag'],['j','Journal'],['m','Map'],['k','Talents']]) {
      await key(shortcut,expected);
      await key('Escape','Walk');
    }
    await key('F1','Guide');
    await key('Escape','Pause');
    await key('Escape','Walk');
    await state('Walk');
  });
});
test('English, portrait touch, inventory and a rotation during play', async () => {
  await session(true, async ({ page, state, tap, ready }) => {
    await tap(195,610,'Walk');
    await tap(310,91,'Bag');
    await tap(334,80,'Walk');
    await tap(358,90,'Pause');
    await tap(180,170,'Walk');
    await page.setViewportSize({ width: 844, height: 390 });
    await page.waitForFunction(() => {
      const c = document.querySelector('canvas');
      return c.width > c.height && document.documentElement.scrollWidth <= innerWidth;
    });
    await state('Walk');
    await page.setViewportSize(phone);
    await page.waitForTimeout(900);
    await page.reload({ waitUntil:'domcontentloaded' });
    await ready(/Continue/);
    await tap(195,610,'Walk');
  });
});

test('Asking Mila about Ada’s father keeps the quest open until accepted', async () => {
  await session(false, async ({ page, key, ready, state }) => {
    const news = page.locator('#valley-news');
    await key('Enter','Walk');

    // Approach the miller from the crossroads. A slower renderer may cover
    // less ground per keyboard press. Listen for her before moving on.
    await page.keyboard.press('a',{ delay: 455 });
    await page.keyboard.press('w',{ delay: 2350 });
    for (let step = 0; step < 15; step++) {
      await page.keyboard.press('f',{ delay: 120 });
      await page.waitForTimeout(195);
      const screen = await page.locator('body').getAttribute('data-panel');
      if (screen === 'Dialogue') break;
      assert.equal(screen,'Walk');
      await page.keyboard.press('w',{ delay: 375 });
    }
    assert.equal(await page.locator('body').getAttribute('data-panel'),'Dialogue');
    await state('Dialogue');
    assert.match(await news.innerText(),/Mila.+Po siedmich rokoch/u);

    await key('2','Dialogue');
    assert.match(await news.innerText(),/Včera tu bol.+Idem po Nika/u);
    await key('Escape','Walk');
    await key('f','Dialogue');
    assert.match(await news.innerText(),/Idem po Nika/u);
    await key('1','Walk');
    await key('p','Pause');
    await page.waitForTimeout(1000);
    await page.reload({ waitUntil: 'domcontentloaded' });
    await ready(/Pokračovať/u);
    await key('Enter','Walk');
    await key('f','Dialogue');
    assert.match(await news.innerText(),/Prejdi popri kováčovi/u);
  });
});

test('Portrait pack filters select the matching items and the journal opens by touch', async () => {
  await session(true, async ({ page, tap }) => {
    const news = page.locator('#valley-news');
    await tap(195,610,'Walk');
    await tap(310,91,'Bag');
    assert.match(await news.innerText(),/Equipment.+Surveyor's blade.+Worn/u);
    await tap(235,209,'Bag');
    assert.match(await news.innerText(),/Equipment.+Tonic\s+×3/u);
    await tap(151,209,'Bag');
    assert.match(await news.innerText(),/Equipment.+Surveyor's blade.+Worn/u);
    await tap(151,161,'Journal');
    assert.match(await news.innerText(),/Journal/u);
    await tap(334,80,'Walk');
  });
});

test('Continuing one profile across mouse and touch keeps the right travel controls', async () => {
  let profile;
  await session(false, async ({ page, key }) => {
    await key('Enter','Walk');
    await key('p','Pause');
    profile = await page.context().storageState({ indexedDB: true });
    assert.equal(profile.origins.length, 1);
  });
  await session(true, async ({ page, tap }) => {
    await tap(195,585,'Walk');
    await tap(358,90,'Pause');
    profile = await page.context().storageState({ indexedDB: true });
  }, profile);
  await session(false, async ({ key }) => {
    await key('Enter','Walk');
    await key('p','Pause');
  }, profile);
});

test('The full game viewport stays inside a narrow or rotated portfolio frame', async () => {
  const page = await browser.newPage({ viewport: { width: 360, height: 800 }, isMobile: true, hasTouch: true });
  const errors = [];
  page.on('pageerror', err => errors.push(err.message));
  try {
    await page.route(origin + '/host', route => route.fulfill({
      contentType: 'text/html',
      body: '<!doctype html><meta name="viewport" content="width=device-width,initial-scale=1">' +
        '<style>body{margin:0 18px}iframe{display:block;width:100%;height:530px;border:0}</style>' +
        '<iframe src="/?lang=en" title="Game"></iframe>',
    }));
    await page.goto(origin + '/host', { waitUntil: 'domcontentloaded' });
    const frame = page.frameLocator('iframe');
    await frame.locator('body[data-ready="true"]').waitFor({ state: 'attached', timeout: 125000 });
    for (const [width, height] of [[360,800], [320,640], [412,915], [844,390], [568,320], [375,812]]) {
      await page.setViewportSize({ width, height });
      const result = await frame.locator('#app').evaluate(async el => {
        await new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)));
        return [innerWidth, document.documentElement.scrollWidth,
          el.getBoundingClientRect().width, el.querySelector('canvas').getBoundingClientRect().right];
      });
      assert.deepEqual(result, Array(4).fill(width - 36));
    }
    assert.deepEqual(errors, []);
  } finally { await page.close(); }
});

test('The portfolio sizes its own frame, in both rotation orders and fullscreen', async () => {
  const page = await browser.newPage({ viewport: phone, isMobile: true, hasTouch: true, deviceScaleFactor: 2 });
  const errors = [];
  page.on('pageerror', err => errors.push(err.message));
  try {
    await page.route(origin + '/fixed', route => route.fulfill({
      contentType: 'text/html',
      body: '<!doctype html><meta name="viewport" content="width=device-width,initial-scale=1">' +
        '<style>body{margin:0}iframe{display:block;width:90vw;height:min(530px,100dvh);border:0}</style>' +
        '<script>window.changes=0;addEventListener("message",e=>{if(e.data.kind==="lab-height")changes++})</script>' +
        '<iframe src="/?lang=sk&story=1&fit=host" title="Game"></iframe>' +
        '<button onclick="document.querySelector(\'iframe\').requestFullscreen()">Fullscreen</button>',
    }));
    await page.goto(origin + '/fixed', { waitUntil: 'domcontentloaded' });
    const frame = page.frameLocator('iframe');
    const expect = async panel => {
      await frame.locator('body[data-ready="true"][data-panel="' + panel + '"]')
        .waitFor({ state: 'attached', timeout: 125000 });
      await page.waitForTimeout(500);
    };
    const rotate = async (width, height) => {
      await page.setViewportSize({ width, height });
      const result = await frame.locator('#app').evaluate(async el => {
        await new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)));
        const canvas = el.querySelector('canvas').getBoundingClientRect();
        return [innerWidth, innerHeight, canvas.left, canvas.top, canvas.right, canvas.bottom];
      });
      const [w, h, x, y, right, bottom] = result;
      assert.deepEqual([x, y, right, bottom], [0, 0, w, h]);
      assert.ok(h <= height && w <= width);
      assert.equal(await page.evaluate(() => window.changes), 0);
    };
    await expect('Cover');
    await page.touchscreen.tap(175, 334);
    await expect('Walk');
    for (const [w, h] of [[568,320],[844,390],[568,320],[320,568],[540,320],[390,844]]) await rotate(w,h);
    await page.getByRole('button').tap();
    await page.waitForFunction(() => document.fullscreenElement?.tagName === 'IFRAME');
    for (const [w, h] of [[390,844],[568,320],[844,390],[390,844]]) await rotate(w,h);
    assert.deepEqual(errors, []);
  } finally { await page.close(); }
});
