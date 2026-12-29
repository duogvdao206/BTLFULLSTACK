using Microsoft.AspNetCore.Identity;
using TraSua.Api.Auth;
using TraSua.Api.Entities;

namespace TraSua.Api.Data;

/// <summary>Dữ liệu mẫu để demo. Chỉ chạy khi database còn trống.</summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        SeedDemoData(db);
        SeedMoreProducts(db);
        EnsureUser(db, "staff", "Staff@123", "Nhân viên Quận 1", Roles.Staff, "Chi nhánh Quận 1");
    }

    /// <summary>Thêm món mẫu cho bảng thực đơn (chỉ chạy 1 lần).</summary>
    private static void SeedMoreProducts(AppDbContext db)
    {
        if (db.Ingredients.Any(x => x.Name == "Sữa tươi")) return;

        var ingredients = db.Ingredients.ToDictionary(x => x.Name);
        Ingredient Use(string name, string unit, decimal cost)
        {
            if (!ingredients.TryGetValue(name, out var item))
                ingredients[name] = item = new Ingredient { Name = name, Unit = unit, CostPerUnit = cost };
            return item;
        }

        var milk = Use("Sữa tươi", "ml", 35);
        var tea = Use("Trà đen", "g", 250);
        var sugar = Use("Đường", "g", 25);
        var pearl = Use("Trân châu", "g", 60);
        var brownSugar = Use("Đường đen", "g", 70);
        var matcha = Use("Bột matcha", "g", 900);
        var strawberry = Use("Dâu tây", "g", 150);
        var taro = Use("Khoai môn", "g", 90);
        var peach = Use("Đào ngâm", "g", 110);
        var lychee = Use("Vải ngâm", "g", 100);

        var existing = db.Products.Select(x => x.Name).ToHashSet();
        void Add(string name, string category, decimal price, params (Ingredient Item, decimal Quantity)[] recipe)
        {
            if (existing.Contains(name)) return;
            db.Products.Add(new Product
            {
                Name = name, Category = category, Price = price,
                RecipeItems = [.. recipe.Select(r => new RecipeItem { Ingredient = r.Item, Quantity = r.Quantity })],
            });
        }

        Add("Sữa tươi đường đen", "Sữa tươi", 39000, (milk, 150), (brownSugar, 30), (pearl, 50));
        Add("Matcha kem sữa", "Sữa tươi", 42000, (milk, 150), (matcha, 5), (sugar, 15));
        Add("Trà sữa dâu tây", "Trà sữa", 40000, (tea, 8), (milk, 80), (strawberry, 60));
        Add("Trà sữa khoai môn", "Trà sữa", 38000, (tea, 8), (milk, 80), (taro, 50));
        Add("Trà đào cam sả", "Trà trái cây", 35000, (tea, 8), (peach, 60), (sugar, 20));
        Add("Trà vải hoa hồng", "Trà trái cây", 35000, (tea, 8), (lychee, 60), (sugar, 20));

        db.SaveChanges();
    }

    private static void EnsureUser(
        AppDbContext db, string username, string password, string fullName, string role, string branchName)
    {
        if (db.Users.Any(x => x.Username == username)) return;

        var user = new User
        {
            Username = username, FullName = fullName, Role = role,
            Branch = db.Branches.FirstOrDefault(x => x.Name == branchName),
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, password);
        db.Users.Add(user);
        db.SaveChanges();
    }

    private static void SeedDemoData(AppDbContext db)
    {
        if (db.Users.Any()) return;

        var q1 = new Branch { Name = "Chi nhánh Quận 1", Address = "12 Lê Lợi, Quận 1", Phone = "0901000001" };
        var td = new Branch { Name = "Chi nhánh Thủ Đức", Address = "45 Võ Văn Ngân, Thủ Đức", Phone = "0901000002" };

        var tea = new Ingredient { Name = "Trà đen", Unit = "g", CostPerUnit = 250 };
        var milk = new Ingredient { Name = "Sữa đặc", Unit = "ml", CostPerUnit = 80 };
        var sugar = new Ingredient { Name = "Đường", Unit = "g", CostPerUnit = 25 };
        var pearl = new Ingredient { Name = "Trân châu", Unit = "g", CostPerUnit = 60 };

        var classic = new Product
        {
            Name = "Trà sữa truyền thống", Category = "Trà sữa", Price = 30000,
            RecipeItems =
            [
                new() { Ingredient = tea, Quantity = 8 },
                new() { Ingredient = milk, Quantity = 40 },
                new() { Ingredient = sugar, Quantity = 20 },
            ]
        };
        var withPearl = new Product
        {
            Name = "Trà sữa trân châu", Category = "Trà sữa", Price = 35000,
            RecipeItems =
            [
                new() { Ingredient = tea, Quantity = 8 },
                new() { Ingredient = milk, Quantity = 40 },
                new() { Ingredient = sugar, Quantity = 20 },
                new() { Ingredient = pearl, Quantity = 50 },
            ]
        };

        var hasher = new PasswordHasher<User>();
        User NewUser(string username, string password, string fullName, string role, Branch? branch)
        {
            var user = new User { Username = username, FullName = fullName, Role = role, Branch = branch };
            user.PasswordHash = hasher.HashPassword(user, password);
            return user;
        }

        db.AddRange(q1, td, classic, withPearl);
        db.AddRange(
            NewUser("admin", "Admin@123", "Quản trị viên", Roles.Admin, null),
            NewUser("manager", "Manager@123", "Quản lý Quận 1", Roles.Manager, q1));

        // Đơn hàng mẫu 14 ngày gần nhất
        var random = new Random(1);
        for (var day = 0; day < 14; day++)
        {
            foreach (var branch in new[] { q1, td })
            {
                for (var i = random.Next(3, 10); i > 0; i--)
                {
                    var product = random.Next(2) == 0 ? classic : withPearl;
                    var quantity = random.Next(1, 4);
                    db.Orders.Add(new Order
                    {
                        Branch = branch,
                        CreatedAt = DateTime.UtcNow.AddDays(-day),
                        TotalAmount = product.Price * quantity,
                        Items = [new() { Product = product, Quantity = quantity, UnitPrice = product.Price }]
                    });
                }
            }
        }

        db.SaveChanges();
    }
}
