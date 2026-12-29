using System.Linq.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TraSua.Api.Auth;
using TraSua.Api.Data;
using TraSua.Api.Dtos;
using TraSua.Api.Entities;

namespace TraSua.Api.Controllers;

/// <summary>
/// CRUD dùng chung. Thêm module mới = kế thừa class này và viết 3 hàm: Projection, Search, Apply.
/// Quyền xem: khai báo [Authorize(Policy = ...)] ở class con. Thêm/sửa/xóa: ManageCatalog.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public abstract class CrudControllerBase<TEntity, TDto, TRequest>(AppDbContext db) : ControllerBase
    where TEntity : BaseEntity, new()
{
    protected AppDbContext Db { get; } = db;

    /// <summary>Đổi Entity sang Dto (EF dịch thẳng thành câu SELECT).</summary>
    protected abstract Expression<Func<TEntity, TDto>> Projection { get; }

    /// <summary>Lọc theo từ khóa.</summary>
    protected abstract IQueryable<TEntity> Search(IQueryable<TEntity> query, string keyword);

    /// <summary>Chép dữ liệu từ request vào entity.</summary>
    protected abstract void Apply(TRequest request, TEntity entity);

    /// <summary>Override khi cần Include dữ liệu liên quan trước khi sửa.</summary>
    protected virtual IQueryable<TEntity> QueryForUpdate() => Db.Set<TEntity>();

    /// <summary>Override để giới hạn dữ liệu theo người đang đăng nhập.</summary>
    protected virtual IQueryable<TEntity> Scope(IQueryable<TEntity> query) => query;

    [HttpGet]
    public async Task<PagedResult<TDto>> GetAll(string? search, int page = 1, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = Scope(Db.Set<TEntity>().AsNoTracking());
        if (!string.IsNullOrWhiteSpace(search)) query = Search(query, search.Trim());

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(Projection)
            .ToListAsync();

        return new PagedResult<TDto>(items, total, page, pageSize);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TDto>> GetById(int id)
    {
        var dto = await FindDto(id);
        return dto is null ? NotFound() : dto;
    }

    [HttpPost]
    [Authorize(Policy = Policies.ManageCatalog)]
    public async Task<ActionResult<TDto>> Create(TRequest request)
    {
        var entity = new TEntity();
        Apply(request, entity);
        Db.Add(entity);
        await Db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, await FindDto(entity.Id));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Policies.ManageCatalog)]
    public async Task<ActionResult<TDto>> Update(int id, TRequest request)
    {
        var entity = await QueryForUpdate().FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null) return NotFound();

        Apply(request, entity);
        await Db.SaveChangesAsync();
        return (await FindDto(id))!;
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.ManageCatalog)]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await Db.Set<TEntity>().FindAsync(id);
        if (entity is null) return NotFound();

        Db.Remove(entity);
        await Db.SaveChangesAsync(); // trùng tên / đang được dùng -> ExceptionHandler trả 409
        return NoContent();
    }

    private Task<TDto?> FindDto(int id) => Scope(Db.Set<TEntity>().AsNoTracking())
        .Where(x => x.Id == id).Select(Projection).FirstOrDefaultAsync();
}
