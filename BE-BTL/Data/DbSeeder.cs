using Microsoft.AspNetCore.Identity;
using TraSua.Api.Entities;

namespace TraSua.Api.Data;

/// <summary>Dữ liệu mẫu để demo. Chỉ chạy khi database còn trống.</summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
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
