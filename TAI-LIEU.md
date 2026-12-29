# Hệ thống quản lý chuỗi cửa hàng trà sữa

## 1. Công nghệ

| Phần | Dùng gì |
|---|---|
| FE (`FE-BTL`) | Vue 3 (`<script setup>`), Vuetify 4, Pinia, vue-router, axios, Vite |
| BE (`BE-BTL`) | ASP.NET Core Web API (.NET 9), Entity Framework Core, JWT, Swagger |
| Database | SQL Server Express (`.\SQLEXPRESS`), tên DB: `TraSuaDb`. Không dùng XAMPP. Xem dữ liệu bằng SSMS, Windows Authentication |

## 2. Cách chạy

Mở **2 terminal**.

```powershell
# Terminal 1 - BE
cd BE-BTL
dotnet run

# Terminal 2 - FE
cd FE-BTL
npm install      # chỉ cần lần đầu
npm run dev
```

- Web: http://localhost:5173
- Swagger: http://localhost:5080/swagger

Database tự được tạo và có sẵn dữ liệu mẫu khi BE chạy lần đầu.

| Tài khoản | Mật khẩu | Quyền |
|---|---|---|
| `admin` | `Admin@123` | Xem, thêm, sửa, xóa tất cả |
| `manager` | `Manager@123` | Chỉ xem; doanh thu chỉ thấy Chi nhánh Quận 1 |

### Test API trên Swagger
1. Gọi `POST /api/auth/login`, copy chuỗi `token`.
2. Bấm nút **Authorize**, dán token (không cần gõ chữ `Bearer`).

## 3. Chức năng đã có

| Chức năng | Trang FE | API |
|---|---|---|
| Đăng nhập, phân quyền | `/login` | `POST /api/auth/login` |
| Tổng quan (lối tắt) | `/` | |
| Menu có hiệu ứng (không cần đăng nhập) | `/menu` | chưa dùng API |
| Quản lý chi nhánh | `/branches` | `/api/branches` |
| Quản lý nguyên liệu | `/ingredients` | `/api/ingredients` |
| Sản phẩm + công thức pha chế + giá vốn | `/products` | `/api/products` |
| Doanh thu theo chi nhánh, theo ngày | `/revenue` | `GET /api/reports/revenue?from=&to=&branchId=` |

Mỗi bảng CRUD có: tìm kiếm, phân trang, thêm, sửa, xóa. Không xóa được dữ liệu đang được dùng (ví dụ nguyên liệu nằm trong công thức).

## 4. Chức năng chưa làm

- [ ] Bán hàng / tạo đơn (bảng `Orders` đã có, hiện chỉ chứa dữ liệu mẫu)
- [ ] Tồn kho nguyên liệu theo chi nhánh, tự trừ kho khi bán (bảng `BranchStocks` đã có)
- [ ] Quản lý nhân viên / tài khoản
- [ ] Đổi mật khẩu
- [ ] Biểu đồ doanh thu, xuất Excel
- [ ] Manager quản lý riêng chi nhánh của mình ngoài phần doanh thu

## 5. Màu sắc giao diện

Đổi màu tại `FE-BTL/src/plugins/vuetify.js`.

| Tên | Mã màu | Dùng ở đâu |
|---|---|---|
| `primary` | `#8D5B3E` (nâu trà sữa) | Thanh trên cùng, nút chính, công tắc |
| `secondary` | `#D7A86E` (vàng caramel) | Thanh doanh thu theo ngày |
| `success` | mặc định Vuetify (xanh lá) | Nhãn "Hoạt động", thông báo thành công |
| `error` | mặc định Vuetify (đỏ) | Nút xóa, thông báo lỗi |

Giao diện sáng (light), ngôn ngữ Vuetify: tiếng Việt, icon: Material Design Icons (`mdi-...`).

### Trang Menu (`/menu`)

Vào từ nút **Xem menu** ở trang đăng nhập. Đổi vị bằng cách bấm ly nhỏ, nút mũi tên hoặc phím ← →.

| Vị | Màu nền (giữa → rìa) |
|---|---|
| Sữa tươi đường đen | `#b8702f` → `#3d1c0e` |
| Matcha kem sữa | `#8fa832` → `#2f3d0c` |
| Trà sữa dâu tây | `#c93a79` → `#5a0f3a` |
| Trà sữa khoai môn | `#8a63c4` → `#2e1a52` |

| Hiệu ứng | Cách làm |
|---|---|
| Ly cũ thu nhỏ rơi xuống, ly mới nhảy từ dưới lên | `<Transition name="jump">` + `cubic-bezier` cho độ nảy |
| Chữ chạy vào từ hai bên | `<Transition name="from-left / from-right">` |
| Nền đổi màu dần | `<Transition name="fade">` |
| Hạt topping bay | CSS `@keyframes float` |

Mấu chốt: đặt `:key="flavor.id"`, mỗi lần đổi vị Vue sẽ chạy hiệu ứng ra/vào.

- Sửa / thêm vị: `FE-BTL/src/data/flavors.js` (đang ghi cứng ở FE, chưa lấy từ database)
- Ly vẽ bằng SVG: `components/DrinkCup.vue`; trang: `views/MenuView.vue`
- Font: Baloo 2 (`@fontsource/baloo-2`)

## 6. Cấu trúc thư mục

```
FE-BTL/src
  api/          http.js (axios + token), index.js (khai báo API)
  stores/       auth.js, notify.js, crud.js   (Pinia)
  router/       danh sách trang + chặn quyền
  layouts/      menu trái, thanh trên
  components/   CrudPage.vue  (bảng + form dùng chung)
  views/        mỗi trang 1 file

BE-BTL
  Entities/     các bảng
  Dtos/         dữ liệu nhận / trả
  Data/         AppDbContext, DbSeeder (dữ liệu mẫu), Migrations
  Controllers/  CrudControllerBase (CRUD dùng chung) + từng module
  Common/       đổi lỗi database thành thông báo
  Program.cs    cấu hình
```

Luồng chạy: **View → Store (Pinia) → api (axios) → Controller → EF Core → SQL Server**

So với bài đã học: Pinia thay Vuex (không còn `mutations`), `api/` giống `service/studentService.js`.

## 7. Thêm một module mới (ví dụ: Topping)

**BE**
1. `Entities/Entities.cs`: thêm class `Topping : BaseEntity`.
2. `Data/AppDbContext.cs`: thêm `DbSet<Topping>`.
3. `Dtos/Dtos.cs`: thêm `ToppingDto`, `ToppingRequest`.
4. `Controllers/ToppingsController.cs`: copy `IngredientsController.cs` rồi sửa.
5. Cập nhật database:
   ```powershell
   cd BE-BTL
   dotnet tool restore
   dotnet ef migrations add AddTopping -o Data/Migrations
   dotnet run
   ```

**FE**
1. `api/index.js`: `export const toppingApi = crudApi('toppings')`
2. `stores/crud.js`: `export const useToppingStore = defineCrudStore('toppings', toppingApi)`
3. `views/ToppingsView.vue`: copy `IngredientsView.vue` rồi sửa cột và form.
4. `router/index.js`: thêm 1 dòng vào `menuRoutes`.

## 8. Docker

Mở Docker Desktop, tắt `dotnet run` (trùng cổng 5080), rồi ở thư mục gốc:

```powershell
docker compose up --build
```

- Web: http://localhost:8080
- Swagger: http://localhost:5080/swagger
- Docker dùng SQL Server riêng trong container, dữ liệu khác với SQLEXPRESS trên máy.

Chỉ chạy BE + database bằng Docker (FE vẫn `npm run dev`): `docker compose up --build api`

> Phần Docker mới kiểm tra cú pháp file cấu hình, **chưa build và chạy thử**.

## 9. Lỗi hay gặp

| Hiện tượng | Cách xử lý |
|---|---|
| "Không kết nối được máy chủ" | BE chưa chạy |
| BE báo không kết nối được SQL | Mở Services, bật `SQL Server (SQLEXPRESS)` |
| Cổng 5173 / 5080 đã dùng | Tắt terminal cũ đang chạy |
| Muốn làm lại dữ liệu mẫu | `dotnet ef database drop` (**xóa sạch DB**) rồi `dotnet run` |

## 10. Nhật ký thay đổi

- **29/12/2026:** dựng base FE + BE, đăng nhập, chi nhánh, nguyên liệu, sản phẩm + công thức, doanh thu, file Docker.
- **29/12/2026:** thêm trang Menu có hiệu ứng đổi vị.
