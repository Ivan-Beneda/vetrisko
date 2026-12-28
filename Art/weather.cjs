// Make a periodic engraving plate. Each channel is a scalar field (no colour transform).
// Red: five octaves of value noise. Green: cut reeds. Blue: split slate with a lit lip.
const { createCanvas } = require('@napi-rs/canvas')
const fs = require('node:fs')
const path = require('node:path')
const dir = process.argv[2] || path.join(__dirname, '../Assets/Vetrisko/Resources')
const N = 512
let seed = 854331
const rand = () => (seed = Math.imul(1664525, seed) + 1013904223 >>> 0) / 4294967296
const wrap = (i, n) => (i % n + n) % n
const index = (x, y, n) => wrap(x, n) + wrap(y, n) * n
const lerp = (a, b, t) => a + (b - a) * t
function smooth (t) {
  t = Math.max(0, Math.min(1, t))
  return t * t * (3 - 2 * t)
}
function field (n) {
  const values = Array.from({ length: n * n }, rand)
  return (u, v) => {
    u *= n
    v *= n
    const x = Math.floor(u)
    const y = Math.floor(v)
    const dx = smooth(u - x)
    return lerp(
      lerp(values[index(x, y, n)], values[index(x + 1, y, n)], dx),
      lerp(values[index(x, y + 1, n)], values[index(x + 1, y + 1, n)], dx),
      smooth(v - y))
  }
}

const noise = [field(5), field(10), field(22), field(57), field(121)]
const dyes = [0.42, 0.26, 0.17, 0.09, 0.06]
function paper (u, v) {
  let n = 0
  for (let i = 0; i < dyes.length; i++) n += noise[i](u, v) * dyes[i]
  return (n - 0.5) * 1.65 + 0.5
}

const cuts = new Float32Array(N * N).fill(0.5)
for (let i = 0; i < 11470; i++) {
  const x = rand() * N
  const y = rand() * N
  const t = paper(x / N, y / N)
  const angle = 0.77 + t * 5 + rand() * 1.95
  const a = Math.cos(angle)
  const b = Math.sin(angle)
  const reach = 2.4 + rand() ** 2 * 11
  const thickness = 0.77 + rand() * 2.2
  const light = (rand() > 0.32 ? rand() : -rand()) * 0.5
  const r = Math.ceil(reach)
  for (let j = Math.floor(y) - r; j <= y + r; j++) {
    for (let k = Math.floor(x) - r; k <= x + r; k++) {
      const along = ((k - x) * a + (j - y) * b) / reach
      const across = ((j - y) * a - (k - x) * b) / thickness
      const edge = 1 - Math.abs(along) - Math.abs(across + along * along * 0.37)
      if (edge > 0) {
        const q = index(k, j, N)
        cuts[q] = lerp(cuts[q], 0.53 + light, smooth(edge * 3.4))
      }
    }
  }
}

const ny = 14
const nx = 10
const chisel = Array.from({ length: nx * ny }, () => ({
  u: rand() * 0.83 + 0.085,
  v: rand() * 0.84 + 0.08,
  tone: 0.48 + 0.32 * rand()
}))
function slate (u, v) {
  const m = (u + noise[2](u, v) * 0.017 + noise[4](u, v) * 0.006) * nx
  const n = (v + noise[1](u, v) * 0.023 + noise[3](u, v) * 0.009) * ny
  let nearest = 10
  let second = 10
  let value = 0
  let light = 0
  for (let j = Math.floor(n) - 1; j <= Math.floor(n) + 1; j++) {
    for (let i = Math.floor(m) - 1; i <= Math.floor(m) + 1; i++) {
      const rock = chisel[wrap(i, nx) + nx * wrap(j, ny)]
      const x = i + rock.u - m
      const y = j + rock.v - n
      const d = x * x + y * y
      if (d < nearest) {
        second = nearest
        nearest = d
        value = rock.tone
        light = (y + x * 0.36) * 0.38
      } else if (d < second) second = d
    }
  }
  const edge = Math.sqrt(second) - Math.sqrt(nearest)
  const lip = smooth((edge - 0.028) / 0.048)
  return lerp(0.12 + light * 0.06, value + light * (1 - smooth((edge - 0.1) / 0.073)), lip)
}

const canvas = createCanvas(N, N)
const ctx = canvas.getContext('2d')
const image = ctx.createImageData(N, N)
for (let y = 0; y < N; y++) {
  for (let x = 0; x < N; x++) {
    const k = x + y * N
    image.data[4 * k] = paper(x / N, y / N) * 255
    image.data[4 * k + 1] = cuts[k] * 255
    image.data[4 * k + 2] = slate(x / N, y / N) * 255
    image.data[4 * k + 3] = 255
  }
}
ctx.putImageData(image, 0, 0)
fs.mkdirSync(dir, { recursive: true })
fs.writeFileSync(path.join(dir, 'Weather.png'), canvas.toBuffer('image/png'))
