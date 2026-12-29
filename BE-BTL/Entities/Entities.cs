namespace TraSua.Api.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public static class Roles
{
    public const string Admin = "Admin";     // quản trị toàn chuỗi
    public const string Manager = "Manager"; // quản lý 1 chi nhánh
    public const string Staff = "Staff";     // nhân viên bán hàng
}

public class User : BaseEntity
{
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = Roles.Staff;
    public int? BranchId { get; set; }
    public Branch? Branch { get; set; }
}

public class Branch : BaseEntity
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Ingredient : BaseEntity
{
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";       // g, ml, cái...
    public decimal CostPerUnit { get; set; }     // giá vốn / 1 đơn vị
    public bool IsActive { get; set; } = true;
}

public class Product : BaseEntity
{
    public string Name { get; set; } = "";
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public List<RecipeItem> RecipeItems { get; set; } = [];
}

/// <summary>Công thức pha chế: 1 ly sản phẩm cần bao nhiêu nguyên liệu.</summary>
public class RecipeItem
{
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
    public decimal Quantity { get; set; }
}

/// <summary>Tồn kho nguyên liệu của từng chi nhánh (chưa có API, để mở rộng).</summary>
public class BranchStock
{
    public int BranchId { get; set; }
    public Branch? Branch { get; set; }
    public int IngredientId { get; set; }
    public Ingredient? Ingredient { get; set; }
    public decimal Quantity { get; set; }
}

public class Order : BaseEntity
{
    public int BranchId { get; set; }
    public Branch? Branch { get; set; }
    public decimal TotalAmount { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }       // giá tại thời điểm bán
}
