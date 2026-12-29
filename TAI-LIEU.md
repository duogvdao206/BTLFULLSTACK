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
| `admin` | `Admin@123` | Quản trị viên (chủ chuỗi) |
| `manager` | `Manager@123` | Quản lý Chi nhánh Quận 1 |
| `staff` | `Staff@123` | Nhân viên Quận 1 |

### Test API trên Swagger
1. Gọi `POST /api/auth/login`, copy chuỗi `token`.
2. Bấm nút **Authorize**, dán token (không cần gõ chữ `Bearer`).

## 3. Chức năng đã có

| Chức năng | Trang FE | API |
|---|---|---|
| Trang chủ cho khách: hiệu ứng chọn vị | `/` | |
| Thực đơn dạng bảng ngang (nhóm theo cột "Loại" của sản phẩm) | `/thuc-don` | `/api/public/products` |
| Địa chỉ chi nhánh cho khách | `/chi-nhanh` | `/api/public/branches` |
| Đăng nhập | `/login` | `POST /api/auth/login` |
| Tổng quan (lối tắt) | `/quan-ly` | |
| Quản lý chi nhánh | `/quan-ly/chi-nhanh` | `/api/branches` |
| Quản lý nguyên liệu | `/quan-ly/nguyen-lieu` | `/api/ingredients` |
| Sản phẩm + công thức pha chế + giá vốn | `/quan-ly/san-pham` | `/api/products` |
| Doanh thu theo chi nhánh, theo ngày | `/quan-ly/doanh-thu` | `GET /api/reports/revenue?from=&to=&branchId=` |

Mỗi bảng CRUD có: tìm kiếm, phân trang, thêm, sửa, xóa. Không xóa được dữ liệu đang được dùng (ví dụ nguyên liệu nằm trong công thức).

## Phân quyền

Có 4 vai: **Admin**, **Quản lý** (`Manager`), **Nhân viên** (`Staff`), **Khách** (chưa đăng nhập).

| Chức năng | Admin | Quản lý | Nhân viên | Khách |
|---|---|---|---|---|
| Trang chủ, thực đơn, địa chỉ quán | ✅ | ✅ | ✅ | ✅ |
| Chi nhánh | Thêm, sửa, xóa | Xem quán mình | ❌ | ❌ |
| Nguyên liệu | Thêm, sửa, xóa | Xem | ❌ | ❌ |
| Sản phẩm, công thức | Thêm, sửa, xóa | Xem | Xem, không thấy giá vốn | ❌ |
| Doanh thu | Tất cả | Quán mình | ❌ | ❌ |

Khách bấm **Quản lý** hoặc gõ đường dẫn `/quan-ly/...` thì bị đưa tới trang đăng nhập, đăng nhập xong quay lại đúng trang đó.

**Quyền chỉ khai báo ở 2 file** (sửa thì sửa cả hai):

| | File | Dùng ở đâu |
|---|---|---|
| BE (chặn thật) | `BE-BTL/Auth/Permissions.cs` | `[Authorize(Policy = Policies.ViewProducts)]` |
| FE (ẩn/hiện) | `FE-BTL/src/auth/permissions.js` | `auth.can('products.view')`, `meta.permission` trong router |

Quy định đã thống nhất cho chức năng **sắp làm**:

| Chức năng | Admin | Quản lý | Nhân viên |
|---|---|---|---|
| Tạo đơn bán hàng | ❌ | ✅ | ✅ |
| Xem đơn hàng | Tất cả | Quán mình | Đơn mình tạo |
| Tồn kho, nhập kho | Xem tất cả | Quán mình | Xem quán mình |
| Tài khoản | Tạo và quản lý | ❌ | Đổi mật khẩu mình |

## 4. Chức năng chưa làm

- [ ] Bán hàng / tạo đơn (bảng `Orders` đã có, hiện chỉ chứa dữ liệu mẫu)
- [ ] Tồn kho nguyên liệu theo chi nhánh, tự trừ kho khi bán (bảng `BranchStocks` đã có)
- [ ] Quản lý nhân viên / tài khoản
- [ ] Đổi mật khẩu
- [ ] Biểu đồ doanh thu, xuất Excel
- [ ] Khách đặt hàng online

## 5. Màu sắc giao diện

Đổi màu tại `FE-BTL/src/plugins/vuetify.js`.

| Tên | Mã màu | Dùng ở đâu |
|---|---|---|
| `primary` | `#8D5B3E` (nâu trà sữa) | Thanh trên cùng, nút chính, công tắc |
| `secondary` | `#D7A86E` (vàng caramel) | Thanh doanh thu theo ngày |
| `success` | mặc định Vuetify (xanh lá) | Nhãn "Hoạt động", thông báo thành công |
| `error` | mặc định Vuetify (đỏ) | Nút xóa, thông báo lỗi |

Giao diện sáng (light), ngôn ngữ Vuetify: tiếng Việt, icon: Material Design Icons (`mdi-...`).

### Hiệu ứng ở trang chủ (`/`)

Đổi vị bằng cách bấm ly nhỏ, nút mũi tên hoặc phím ← →.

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
- Ly vẽ bằng SVG: `components/public/DrinkCup.vue`; phần hiệu ứng: `components/public/FlavorShowcase.vue`
- Font: Baloo 2 (`@fontsource/baloo-2`)

## 6. Cấu trúc thư mục

```
FE-BTL/src
  auth/          permissions.js            <- ai được làm gì
  router/        danh sách trang + chặn đăng nhập
  layouts/       PublicLayout (khách), AdminLayout (quản lý)
  views/
    public/      trang khách xem được
    admin/       trang quản lý
    LoginView.vue
  components/
    common/      CrudPage.vue (bảng + form dùng chung)
    public/      hiệu ứng trang chủ
  stores/        auth.js, notify.js, crud.js (Pinia)
  api/           http.js (axios + token), index.js (khai báo API)

BE-BTL
  Auth/          Permissions.cs            <- ai được làm gì
  Controllers/   PublicController (khách), CrudControllerBase (CRUD dùng chung), từng module
  Entities/      các bảng
  Dtos/          dữ liệu nhận / trả
  Data/          AppDbContext, DbSeeder (dữ liệu mẫu), Migrations
  Common/        đổi lỗi database thành thông báo
  Program.cs     cấu hình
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
3. `views/admin/ToppingsView.vue`: copy `IngredientsView.vue` rồi sửa cột và form.
4. `router/index.js`: thêm 1 mục vào `menuRoutes`, nhớ ghi `permission`.

Quyền mới: thêm vào cả `Permissions.cs` và `permissions.js`, rồi gắn `[Authorize(Policy = ...)]` lên controller.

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
| `dotnet run` lỗi `MSB4062 ... System.Runtime, Version=10.0.0.0` | Do C# Dev Kit của VS Code đòi .NET 10. Đã chặn trong `TraSua.Api.csproj`, không xóa đoạn đó |
| BE báo không kết nối được SQL | Mở Services, bật `SQL Server (SQLEXPRESS)` |
| Cổng 5173 / 5080 đã dùng | Tắt terminal cũ đang chạy |
| Muốn làm lại dữ liệu mẫu | `dotnet ef database drop` (**xóa sạch DB**) rồi `dotnet run` |

## 10. Nhật ký thay đổi

- **29/12/2026:** dựng base FE + BE, đăng nhập, chi nhánh, nguyên liệu, sản phẩm + công thức, doanh thu, file Docker.
- **29/12/2026:** thêm trang Menu có hiệu ứng đổi vị.
- **29/12/2026:** phân quyền 4 vai, trang chủ cho khách, chia thư mục `public` / `admin`, thêm tài khoản `staff`.
- **29/12/2026:** tách Thực đơn và Chi nhánh thành trang riêng, thêm 6 món mẫu.
