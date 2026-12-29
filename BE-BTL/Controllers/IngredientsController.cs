using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using TraSua.Api.Auth;
using TraSua.Api.Data;
using TraSua.Api.Dtos;
using TraSua.Api.Entities;

namespace TraSua.Api.Controllers;

[Authorize(Policy = Policies.ViewIngredients)]
public class IngredientsController(AppDbContext db)
    : CrudControllerBase<Ingredient, IngredientDto, IngredientRequest>(db)
{
    protected override Expression<Func<Ingredient, IngredientDto>> Projection =>
        x => new IngredientDto(x.Id, x.Name, x.Unit, x.CostPerUnit, x.IsActive);

    protected override IQueryable<Ingredient> Search(IQueryable<Ingredient> query, string keyword) =>
        query.Where(x => x.Name.Contains(keyword));

    protected override void Apply(IngredientRequest request, Ingredient entity)
    {
        entity.Name = request.Name.Trim();
        entity.Unit = request.Unit.Trim();
        entity.CostPerUnit = request.CostPerUnit;
        entity.IsActive = request.IsActive;
    }
}
