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

async function session(touch, run) {
  const page = await browser.newPage({
    viewport: touch ? phone : desktop,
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
    await ready(touch ? /New journey/ : /Nová cesta/);
    const body = page.locator('body');
    assert.equal(await body.getAttribute('data-controls'), touch ? 'touch' : 'keyboard');
    assert.equal(await body.getAttribute('data-motion'), touch ? 'reduced' : 'full');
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
