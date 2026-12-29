using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TraSua.Api.Data;
using TraSua.Api.Dtos;

namespace TraSua.Api.Controllers;

/// <summary>API cho khách chưa đăng nhập. Chỉ trả thông tin được công khai.</summary>
[ApiController]
[Route("api/public")]
[AllowAnonymous]
public class PublicController(AppDbContext db) : ControllerBase
{
    [HttpGet("products")]
    public async Task<List<PublicProductDto>> Products() => await db.Products.AsNoTracking()
        .Where(x => x.IsActive)
        .OrderBy(x => x.Category).ThenBy(x => x.Name)
        .Select(x => new PublicProductDto(x.Id, x.Name, x.Category, x.Price))
        .ToListAsync();

    [HttpGet("branches")]
    public async Task<List<PublicBranchDto>> Branches() => await db.Branches.AsNoTracking()
        .Where(x => x.IsActive)
        .OrderBy(x => x.Name)
        .Select(x => new PublicBranchDto(x.Id, x.Name, x.Address, x.Phone))
        .ToListAsync();
}
