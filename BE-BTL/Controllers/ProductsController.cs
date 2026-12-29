using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TraSua.Api.Data;
using TraSua.Api.Dtos;
using TraSua.Api.Entities;

namespace TraSua.Api.Controllers;

/// <summary>Sản phẩm kèm công thức pha chế.</summary>
public class ProductsController(AppDbContext db)
    : CrudControllerBase<Product, ProductDto, ProductRequest>(db)
{
    protected override Expression<Func<Product, ProductDto>> Projection =>
        x => new ProductDto(x.Id, x.Name, x.Category, x.Price, x.IsActive,
            x.RecipeItems.Select(r => new RecipeItemDto(
                r.IngredientId, r.Ingredient!.Name, r.Ingredient.Unit,
                r.Quantity, r.Quantity * r.Ingredient.CostPerUnit)).ToList());

    protected override IQueryable<Product> Search(IQueryable<Product> query, string keyword) =>
        query.Where(x => x.Name.Contains(keyword) || (x.Category != null && x.Category.Contains(keyword)));

    protected override IQueryable<Product> QueryForUpdate() => Db.Products.Include(x => x.RecipeItems);

    protected override void Apply(ProductRequest request, Product entity)
    {
        entity.Name = request.Name.Trim();
        entity.Category = request.Category;
        entity.Price = request.Price;
        entity.IsActive = request.IsActive;

        // Gộp các dòng trùng nguyên liệu, rồi cập nhật công thức theo danh sách mới
        var wanted = (request.Recipe ?? [])
            .GroupBy(x => x.IngredientId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        entity.RecipeItems.RemoveAll(x => !wanted.ContainsKey(x.IngredientId));
        foreach (var (ingredientId, quantity) in wanted)
        {
            var item = entity.RecipeItems.FirstOrDefault(x => x.IngredientId == ingredientId);
            if (item is null)
                entity.RecipeItems.Add(new RecipeItem { IngredientId = ingredientId, Quantity = quantity });
            else
                item.Quantity = quantity;
        }
    }
}
