// Hiệu ứng "tan mịn": phần tử bị xoá dần từ trái sang phải, vỡ thành bụi bay đi,
// sau đó thu chiều cao lại để các dòng bên dưới trượt lên.
// Dùng: await disintegrate(el) rồi mới xoá dữ liệu.

const COLORS = ['#fff8ec', '#ffffff', '#f3d9b1', '#e2b887']
const SWEEP = 450 // thời gian vệt tan quét hết chiều ngang (ms)

const random = (min, max) => min + Math.random() * (max - min)

function dust(rect) {
  const amount = Math.min(260, Math.round((rect.width * rect.height) / 60))

  for (let i = 0; i < amount; i++) {
    const x = Math.random() * rect.width
    const size = random(1.5, 3.5)
    const dot = document.createElement('span')
    dot.style.cssText = `position:fixed;left:${rect.left + x}px;top:${rect.top + random(0, rect.height)}px;
      width:${size}px;height:${size}px;border-radius:50%;pointer-events:none;z-index:10000;opacity:0;
      background:${COLORS[i % COLORS.length]}`
    document.body.append(dot)

    dot
      .animate(
        [
          { transform: 'none', opacity: 0 },
          { opacity: 1, offset: 0.15 },
          { transform: `translate(${random(10, 70)}px, ${random(-45, 15)}px) scale(0.2)`, opacity: 0 },
        ],
        // hạt nào ở bên phải thì bay sau, khớp với vệt tan
        { duration: random(500, 900), delay: (x / rect.width) * SWEEP, easing: 'ease-out' },
      )
      .finished.finally(() => dot.remove())
  }
}

export async function disintegrate(el) {
  if (!el || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return

  const rect = el.getBoundingClientRect()
  dust(rect)

  const mask = 'linear-gradient(90deg, transparent 33%, #000 66%)'
  Object.assign(el.style, { maskImage: mask, maskSize: '300% 100%', pointerEvents: 'none' })
  await el.animate(
    [
      { maskPosition: '100% 0', filter: 'blur(0)' },
      { maskPosition: '0% 0', filter: 'blur(3px)' },
    ],
    { duration: SWEEP + 150, fill: 'forwards' },
  ).finished

  Object.assign(el.style, { overflow: 'hidden', minHeight: '0' })
  await el.animate(
    [
      { height: `${rect.height}px`, opacity: 0 },
      { height: '0px', paddingTop: '0px', paddingBottom: '0px', marginTop: '0px', marginBottom: '0px', borderWidth: '0px', opacity: 0 },
    ],
    { duration: 220, easing: 'ease-in-out', fill: 'forwards' },
  ).finished
}
