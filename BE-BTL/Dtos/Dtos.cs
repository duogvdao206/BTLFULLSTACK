using System.ComponentModel.DataAnnotations;

namespace TraSua.Api.Dtos;

// *Dto: dữ liệu trả về cho FE. *Request: dữ liệu FE gửi lên.

public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);

public record LoginRequest([Required] string Username, [Required] string Password);
public record RegisterRequest(
    [Required, StringLength(100)] string FullName,
    [Required, StringLength(50, MinimumLength = 3), RegularExpression("^[a-zA-Z0-9._]+$",
        ErrorMessage = "Tên đăng nhập chỉ gồm chữ không dấu, số, dấu chấm và gạch dưới.")] string Username,
    [Required, StringLength(100, MinimumLength = 6)] string Password);
public record UserDto(int Id, string Username, string FullName, string Role, int? BranchId);
public record LoginResponse(string Token, DateTime ExpiresAt, UserDto User);

public record BranchDto(int Id, string Name, string Address, string? Phone, bool IsActive);
public record BranchRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(200)] string Address,
    [StringLength(20)] string? Phone,
    bool IsActive = true);

public record IngredientDto(int Id, string Name, string Unit, decimal CostPerUnit, bool IsActive);
public record IngredientRequest(
    [Required, StringLength(100)] string Name,
    [Required, StringLength(20)] string Unit,
    [Range(0, 1_000_000_000)] decimal CostPerUnit,
    bool IsActive = true);

public record RecipeItemDto(int IngredientId, string IngredientName, string Unit, decimal Quantity, decimal? Cost);
public record RecipeItemRequest(
    [Range(1, int.MaxValue)] int IngredientId,
    [Range(0.01, 1_000_000)] decimal Quantity);

public record ProductDto(
    int Id, string Name, string? Category, decimal Price, bool IsActive,
    IEnumerable<RecipeItemDto> Recipe);
public record ProductRequest(
    [Required, StringLength(100)] string Name,
    [StringLength(50)] string? Category,
    [Range(0, 1_000_000_000)] decimal Price,
    List<RecipeItemRequest>? Recipe,
    bool IsActive = true);

// Dữ liệu công khai cho khách
public record PublicProductDto(int Id, string Name, string? Category, decimal Price);
public record PublicBranchDto(int Id, string Name, string Address, string? Phone);

public record BranchRevenueDto(int BranchId, string BranchName, int OrderCount, decimal Revenue);
public record DailyRevenueDto(DateOnly Date, decimal Revenue);
public record RevenueReportDto(
    decimal TotalRevenue, int OrderCount,
    IReadOnlyList<BranchRevenueDto> Branches,
    IReadOnlyList<DailyRevenueDto> Daily);
