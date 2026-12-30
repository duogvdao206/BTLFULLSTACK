# Hệ thống quản lý chuỗi cửa hàng trà sữa MoMi Tea

Tên quán và logo: `FE-BTL/src/components/common/BrandLogo.vue`, `FE-BTL/public/logo.svg`.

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

Menu khu khách không có mục quản lý. Nhân viên / admin bấm **Đăng nhập** xong tự được chuyển sang `/quan-ly`. Ai gõ đường dẫn `/quan-ly/...` mà chưa đăng nhập thì bị đưa tới trang đăng nhập, đăng nhập xong quay lại đúng trang đó.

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
- [ ] Khách đặt hàng online (đã có giao diện chọn cỡ / số lượng ở trang chủ, **chưa gửi đơn**; cỡ L tạm tính +6.000đ)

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

### Thanh điều hướng liquid glass

File `components/public/GlassNav.vue`, dùng ở khu khách. Thêm mục: thêm 1 dòng vào `items`.

- Kính mờ: `backdrop-filter: blur() saturate()` + viền sáng `box-shadow: inset`
- Ô đang chọn trượt: `translate` theo `--index` + `transition`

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
- **30/12/2026:** thanh điều hướng liquid glass.
- **30/12/2026:** bỏ mục Quản lý khỏi menu khách, thêm khung đặt hàng ở trang chủ.
- **30/12/2026:** thanh top có gạch mảnh, chữ mảnh, nút đăng nhập nổi (sửa trong `layouts/PublicLayout.vue`).
- **30/12/2026:** căn lại ly và chữ ở trang chủ (sửa trong `components/public/FlavorShowcase.vue`).
- **30/12/2026:** thêm ảnh sóng sữa đường đen. Ảnh để trong `FE-BTL/public/images/`, khai báo ở `splash` trong `data/flavors.js`.
- **30/12/2026:** thay trân châu vẽ bằng ảnh thật (`public/images/tran-chau.png`, khai báo `pearl` trong `flavors.js`). Ảnh gốc ở `FE-BTL/anh-goc/`.
- **30/12/2026:** trân châu ảnh thật cho cả 4 vị (`tran-chau*.png` trong `public/images`).
- **30/12/2026:** sóng cho cả 4 vị (`*-song.webp`), trân châu mỗi vị bay một kiểu (`components/public/FlyingPearls.vue`, chọn bằng `burst` trong `flavors.js`).
- **30/12/2026:** trân châu cả 4 vị bung ra từ miệng cốc (nổ tung / xoáy / đài phun / bong bóng). Chỉnh điểm bung bằng `--cup-x`, `--cup-y`, `--start` trong `FlyingPearls.vue`.
- **30/12/2026:** thêm đá lạnh rơi quanh cốc (`IceCubes.vue`), mỗi lần đổi vị xếp ngẫu nhiên lại. Ảnh `public/images/da-1..4.webp`, ảnh gốc ở `anh-goc/da-lanh-goc.png`. Chỉnh chỗ rơi và cỡ đá ở mảng `zones`.
- **30/12/2026:** trân châu cả 4 vị dùng chung một kiểu nổ tung (bỏ xoáy / đài phun / bong bóng và thuộc tính `burst`). Đá và trân châu có viên to, viên nhỏ: cỡ trân châu ở mảng `spots`, cỡ đá ở mảng `zones`.
- **30/12/2026:** thêm đế đường đen dưới đáy cốc (`public/images/duong-den-de.webp`, khai báo bằng `base` trong `flavors.js`; vị nào không có `base` thì không hiện). Chỉnh vị trí ở `.cup-base` trong `FlavorShowcase.vue`.
- **30/12/2026:** đế dưới đáy cốc đổi sang ảnh chỉ có cục đường và trân châu (bỏ sóng sữa). Ảnh gốc: `anh-goc/duong-den-de-goc-2.png`; chỉnh cỡ/vị trí ở `.cup-base`.
- **30/12/2026:** thêm đế bột matcha, lá trà và trân châu cho vị matcha (`public/images/matcha-de.webp`, ảnh gốc `anh-goc/matcha-de-goc.png`).
- **30/12/2026:** thêm đế dâu tây cho vị dâu (`public/images/dau-de.webp`, ảnh gốc `anh-goc/dau-de-goc.png`).
- **30/12/2026:** thêm đế khoai môn, đủ đế cho cả 4 vị (`public/images/khoai-mon-de.webp`, ảnh gốc `anh-goc/khoai-mon-de-goc.png`).
- **30/12/2026:** tách đế ra khỏi cốc (`.base-wrap`, hiệu ứng `base`): cốc nhảy từ dưới lên, đế đi từ dưới lên sau cốc, chậm và êm hơn. Đứng yên thì cốc nhấp nhô (`hover`), đế phập phồng (`breathe`).
- **30/12/2026:** cốc đường đen dùng ảnh thật `public/images/duong-den-ly.webp` (đã tách nền, ảnh gốc `anh-goc/duong-den-ly-goc.png`). Khai báo bằng `cup` trong `flavors.js`; vị chưa có `cup` thì vẫn dùng cốc vẽ.
- **30/12/2026:** đủ ảnh cốc thật cho cả 4 vị (`public/images/*-ly.webp`, đã tách nền; ảnh gốc `anh-goc/*-ly-goc.png`).
- **30/12/2026:** thu gọn thanh trên cùng (thấp hơn, menu kính và nút tài khoản nhỏ lại). Chỉnh ở `PublicLayout.vue` và `GlassNav.vue`.
- **30/12/2026:** cốc to hơn (`scale: 1.15`) và thấp xuống (`translate: 0 30px`) ở `.cup-wrap` trong `FlavorShowcase.vue`; đế hạ và dịch theo.
- **30/12/2026:** thay 4 ảnh cốc bằng ảnh mới không ống hút (ảnh cốc cũ đã xóa), cốc hiển thị to hơn; điểm bung trân châu `--cup-y: 22%`.
- **30/12/2026:** mỗi vị cốc vào một kiểu: đường đen trồi lên (`rise`), matcha xoay nở (`swirl`), dâu thả từ trên (`drop`), khoai môn lướt ngang (`glide`). Chọn bằng `effect` trong `flavors.js`, CSS trong `FlavorShowcase.vue`.
- **30/12/2026:** thanh điều hướng làm trong suốt hơn, mục đang chọn là miếng kính mờ, chữ Baloo 2 (`GlassNav.vue`).
- **30/12/2026:** chữ thanh điều hướng đổi sang Segoe UI (Baloo làm dấu hỏi bị méo ở cỡ nhỏ); đường kẻ dưới thanh top mảnh và nhạt hơn.
- **30/12/2026:** trang chủ có hiệu ứng 3D theo chuột (`src/composables/useMouseParallax.js`, khối "3D theo chuột" trong `FlavorShowcase.vue`; đổi số px/deg để mạnh nhẹ).
- **30/12/2026:** bỏ bóng đổ quanh cốc, đế, đá, trân châu và chữ ở trang chủ cho hình đỡ cứng.
- **30/12/2026:** đã bỏ hiệu ứng 3D theo chuột.
- **30/12/2026:** bỏ khung bao quanh thanh điều hướng, chỉ còn miếng kính mờ ở mục đang chọn.
- **30/12/2026:** dải sóng sữa hiện trọn, không còn bị cắt ngọn (`.splash` trong `FlavorShowcase.vue`).
- **30/12/2026:** đổi sang logo mới của quán `public/logo.png` (ảnh gốc `anh-goc/logo-goc.png`), dùng cho thanh trên cùng, trang đăng nhập, trang quản lý và icon tab; bỏ `logo.svg`.
