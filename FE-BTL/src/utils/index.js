const vnd = new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' })

export const formatMoney = (value) => vnd.format(value ?? 0)

// Luật kiểm tra ô nhập của Vuetify
export const required = (v) => (v !== null && v !== undefined && String(v).trim() !== '') || 'Không được để trống'
export const nonNegative = (v) => Number(v) >= 0 || 'Phải lớn hơn hoặc bằng 0'
export const positive = (v) => Number(v) > 0 || 'Phải lớn hơn 0'
