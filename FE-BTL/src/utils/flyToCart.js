/**
 * Hiệu ứng cốc bay vào giỏ hàng (nút .cart-button trên thanh top).
 * 1 cốc thì bay thẳng; nhiều cốc thì tản ra, gom lại thành chùm rồi cùng bay.
 * Trả về Promise xong khi cốc tới giỏ, lúc đó mới cộng số vào giỏ.
 */
const HEIGHT = 96 // chiều cao 1 cốc (px)
const MAX_CUPS = 6 // nhiều hơn thì chỉ vẽ 6, kèm nhãn ×số lượng

export async function flyToCart({ from, image, quantity = 1 }) {
  const cart = document.querySelector('.cart-button')
  if (!from || !cart || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return

  const start = center(from)
  const end = center(cart)

  // cả chùm nằm trong 1 khung, tâm khung đặt tại chỗ bấm
  const bunch = document.createElement('div')
  Object.assign(bunch.style, {
    position: 'fixed',
    left: `${start.x}px`,
    top: `${start.y}px`,
    zIndex: 3000,
    pointerEvents: 'none',
  })

  const count = Math.min(quantity, MAX_CUPS)
  const cups = Array.from({ length: count }, (_, i) => {
    const img = document.createElement('img')
    img.src = image
    img.alt = ''
    Object.assign(img.style, {
      position: 'absolute',
      height: `${HEIGHT}px`,
      left: 0,
      top: 0,
      translate: '-50% -50%',
      zIndex: i,
    })
    bunch.append(img)
    return img
  })
  if (quantity > 1) bunch.append(label(quantity))
  document.body.append(bunch)

  try {
    if (count > 1) await gather(cups)
    await fly(bunch, end.x - start.x, end.y - start.y)
  } finally {
    bunch.remove()
  }

  // giỏ nảy một cái khi nhận hàng
  cart.animate([{ scale: 1 }, { scale: 1.35 }, { scale: 1 }], { duration: 320, easing: 'ease-out' })
}

const center = (el) => {
  const box = el.getBoundingClientRect()
  return { x: box.x + box.width / 2, y: box.y + box.height / 2 }
}

// các cốc bung ra hai bên rồi chụm sát vào nhau
function gather(cups) {
  return Promise.all(
    cups.map((cup, i) => {
      const side = i - (cups.length - 1) / 2 // -2.5 ... 2.5
      const spread = `translate(${side * 58}px, ${-40 - (i % 2) * 24}px) rotate(${side * 9}deg)`
      const packed = `translate(${side * 17}px, ${Math.abs(side) * 5 - 20}px) rotate(${side * 6}deg)`
      return cup.animate(
        [
          { transform: 'scale(0.4)', opacity: 0 },
          { transform: spread, opacity: 1, offset: 0.45 },
          { transform: packed, opacity: 1 },
        ],
        { duration: 620, delay: i * 45, easing: 'ease-in-out', fill: 'both' },
      ).finished
    }),
  )
}

// bay theo đường cong: vọt lên trước rồi chui vào giỏ, vừa bay vừa nhỏ lại
function fly(bunch, dx, dy) {
  return bunch.animate(
    [
      { transform: 'translate(0, 0) scale(1)' },
      { transform: `translate(${dx * 0.35}px, ${dy * 0.75 - 60}px) scale(0.85)`, offset: 0.45 },
      { transform: `translate(${dx}px, ${dy}px) scale(0.18)`, opacity: 0.6 },
    ],
    { duration: 800, easing: 'cubic-bezier(0.5, 0, 0.6, 1)', fill: 'forwards' },
  ).finished
}

function label(quantity) {
  const tag = document.createElement('span')
  tag.textContent = `×${quantity}`
  Object.assign(tag.style, {
    position: 'absolute',
    left: '24px',
    top: '10px',
    zIndex: MAX_CUPS + 1,
    padding: '2px 10px',
    borderRadius: '999px',
    background: '#e0453a',
    color: '#fff',
    font: '700 15px "Segoe UI", sans-serif',
    whiteSpace: 'nowrap',
  })
  return tag
}
