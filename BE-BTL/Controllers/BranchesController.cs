using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using TraSua.Api.Auth;
using TraSua.Api.Data;
using TraSua.Api.Dtos;
using TraSua.Api.Entities;

namespace TraSua.Api.Controllers;

[Authorize(Policy = Policies.ViewBranches)]
public class BranchesController(AppDbContext db)
    : CrudControllerBase<Branch, BranchDto, BranchRequest>(db)
{
    // Quản lý chỉ thấy chi nhánh của mình
    protected override IQueryable<Branch> Scope(IQueryable<Branch> query)
    {
        if (!User.IsInRole(Roles.Manager)) return query;
        var ownBranch = User.BranchId();
        return query.Where(x => x.Id == ownBranch);
    }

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
