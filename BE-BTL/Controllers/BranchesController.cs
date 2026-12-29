using System.Linq.Expressions;
using TraSua.Api.Data;
using TraSua.Api.Dtos;
using TraSua.Api.Entities;

namespace TraSua.Api.Controllers;

public class BranchesController(AppDbContext db)
    : CrudControllerBase<Branch, BranchDto, BranchRequest>(db)
{
    protected override Expression<Func<Branch, BranchDto>> Projection =>
        x => new BranchDto(x.Id, x.Name, x.Address, x.Phone, x.IsActive);

    protected override IQueryable<Branch> Search(IQueryable<Branch> query, string keyword) =>
        query.Where(x => x.Name.Contains(keyword) || x.Address.Contains(keyword));

    protected override void Apply(BranchRequest request, Branch entity)
    {
        entity.Name = request.Name.Trim();
        entity.Address = request.Address.Trim();
        entity.Phone = request.Phone;
        entity.IsActive = request.IsActive;
    }
}
