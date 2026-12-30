using Microsoft.AspNetCore.Authorization;

namespace TraSua.Api.Auth;

// ĐÂY LÀ NƠI DUY NHẤT khai báo quyền của BE.
// FE có file tương ứng: FE-BTL/src/auth/permissions.js (sửa thì sửa cả hai).
// Khách chưa đăng nhập không có role, chỉ gọi được các API [AllowAnonymous].

public static class Roles
{
    public const string Admin = "Admin";     // chủ chuỗi, quản lý toàn bộ
    public const string Manager = "Manager"; // quản lý 1 chi nhánh
    public const string Staff = "Staff";     // nhân viên bán hàng
    public const string Customer = "Customer"; // khách tự đăng ký, không vào được trang quản lý
}

/// <summary>Tên quyền dùng trong [Authorize(Policy = ...)].</summary>
public static class Policies
{
    public const string ViewBranches = "branches.view";
    public const string ViewIngredients = "ingredients.view";
    public const string ViewProducts = "products.view";
    public const string ViewCost = "cost.view";
    public const string ViewRevenue = "revenue.view";
    public const string ManageCatalog = "catalog.manage"; // thêm/sửa/xóa

    private static readonly Dictionary<string, string[]> Map = new()
    {
        [ViewBranches] = [Roles.Admin, Roles.Manager],
        [ViewIngredients] = [Roles.Admin, Roles.Manager],
        [ViewProducts] = [Roles.Admin, Roles.Manager, Roles.Staff],
        [ViewCost] = [Roles.Admin, Roles.Manager],
        [ViewRevenue] = [Roles.Admin, Roles.Manager],
        [ManageCatalog] = [Roles.Admin],
    };

    public static void Register(AuthorizationOptions options)
    {
        foreach (var (name, roles) in Map)
            options.AddPolicy(name, p => p.RequireRole(roles));
    }

    /// <summary>Kiểm tra quyền ngay trong code (ví dụ để ẩn bớt dữ liệu).</summary>
    public static bool Allows(this System.Security.Claims.ClaimsPrincipal user, string policy) =>
        Map[policy].Any(user.IsInRole);

    /// <summary>Chi nhánh của người đang đăng nhập (null nếu không gắn chi nhánh).</summary>
    public static int? BranchId(this System.Security.Claims.ClaimsPrincipal user) =>
        int.TryParse(user.FindFirst("branchId")?.Value, out var id) ? id : null;
}
