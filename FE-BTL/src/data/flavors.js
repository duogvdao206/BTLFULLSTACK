// Các vị ở trang chủ. Thêm vị mới = thêm 1 object.
// splash (không bắt buộc): ảnh sóng nền trong suốt ở đáy trang, để trong public/images/
// pearl  (không bắt buộc): ảnh 1 viên topping, thay cho chấm tròn trong ly và hạt bay
export const flavors = [
  {
    id: 'duong-den', words: ['ĐƯỜNG', 'ĐEN'], name: 'Sữa tươi đường đen', price: 39000,
    description: 'Sữa tươi béo, đường đen nấu chậm và trân châu dẻo.',
    pearl: '/images/tran-chau.png',
    splash: '/images/duong-den-song.webp',
    base: '/images/duong-den-de.webp',
    cup: '/images/duong-den-ly.webp',
    effect: 'rise', // kiểu cốc đi vào: rise | swirl | drop | glide
    background: ['#b8702f', '#3d1c0e'], drink: ['#f6e3c4', '#c98a4b'], topping: '#3a1d10',
  },
  {
    id: 'matcha', words: ['MATCHA', 'KEM'], name: 'Matcha kem sữa', price: 42000,
    description: 'Matcha đậm vị, phủ lớp kem sữa mặn nhẹ.',
    pearl: '/images/tran-chau-matcha.png',
    splash: '/images/matcha-song.webp',
    base: '/images/matcha-de.webp',
    cup: '/images/matcha-ly.webp',
    effect: 'swirl', // kiểu cốc đi vào: rise | swirl | drop | glide
    background: ['#8fa832', '#2f3d0c'], drink: ['#e4efb0', '#86a93a'], topping: '#d9e86a',
  },
  {
    id: 'dau', words: ['DÂU', 'SỮA'], name: 'Trà sữa dâu tây', price: 40000,
    description: 'Dâu tươi xay cùng sữa, chua ngọt dễ uống.',
    pearl: '/images/tran-chau-dau.png',
    splash: '/images/dau-song.webp',
    base: '/images/dau-de.webp',
    cup: '/images/dau-ly.webp',
    effect: 'drop', // kiểu cốc đi vào: rise | swirl | drop | glide
    background: ['#c93a79', '#5a0f3a'], drink: ['#ffd9e4', '#ee6d92'], topping: '#e0304f',
  },
  {
    id: 'khoai-mon', words: ['KHOAI', 'MÔN'], name: 'Trà sữa khoai môn', price: 38000,
    description: 'Khoai môn bùi thơm, sánh mịn, ít ngọt.',
    pearl: '/images/tran-chau-khoai-mon.png',
    splash: '/images/khoai-mon-song.webp',
    base: '/images/khoai-mon-de.webp',
    cup: '/images/khoai-mon-ly.webp',
    effect: 'glide', // kiểu cốc đi vào: rise | swirl | drop | glide
    background: ['#8a63c4', '#2e1a52'], drink: ['#eadcfa', '#a27bd0'], topping: '#f1e6ff',
  },
]
