import http from './http'

// Giống studentService đã học, nhưng viết 1 lần dùng cho mọi bảng
const crudApi = (resource) => ({
  list: (params) => http.get(`/${resource}`, { params }),
  get: (id) => http.get(`/${resource}/${id}`),
  create: (data) => http.post(`/${resource}`, data),
  update: (id, data) => http.put(`/${resource}/${id}`, data),
  remove: (id) => http.delete(`/${resource}/${id}`),
})

export const branchApi = crudApi('branches')
export const ingredientApi = crudApi('ingredients')
export const productApi = crudApi('products')

export const authApi = {
  login: (data) => http.post('/auth/login', data),
  register: (data) => http.post('/auth/register', data),
}

export const reportApi = {
  revenue: (params) => http.get('/reports/revenue', { params }),
}

// Không cần đăng nhập
export const publicApi = {
  products: () => http.get('/public/products'),
  branches: () => http.get('/public/branches'),
}
