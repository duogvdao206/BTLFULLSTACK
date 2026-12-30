// ĐÂY LÀ NƠI DUY NHẤT khai báo quyền của FE.
// BE có file tương ứng: BE-BTL/Auth/Permissions.cs (sửa thì sửa cả hai).
// FE chỉ ẩn/hiện giao diện, BE mới là nơi chặn thật.
// Khách chưa đăng nhập không có role, chỉ xem được trang trong khu public.

export const ROLES = {
  ADMIN: 'Admin',
  MANAGER: 'Manager',
  STAFF: 'Staff',
  CUSTOMER: 'Customer', // khách tự đăng ký
}

export const ROLE_LABELS = {
  Admin: 'Quản trị viên',
  Manager: 'Quản lý chi nhánh',
  Staff: 'Nhân viên',
  Customer: 'Khách hàng',
}

const { ADMIN, MANAGER, STAFF } = ROLES

const PERMISSIONS = {
  'admin.access': [ADMIN, MANAGER, STAFF], // vào khu quản lý
  'branches.view': [ADMIN, MANAGER],
  'ingredients.view': [ADMIN, MANAGER],
  'products.view': [ADMIN, MANAGER, STAFF],
  'cost.view': [ADMIN, MANAGER],
  'revenue.view': [ADMIN, MANAGER],
  'catalog.manage': [ADMIN], // thêm/sửa/xóa
}

export const allows = (role, permission) => PERMISSIONS[permission]?.includes(role) ?? false
