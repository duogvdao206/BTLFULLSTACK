using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TraSua.Api.Data;
using TraSua.Api.Dtos;
using TraSua.Api.Entities;

namespace TraSua.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = $"{Roles.Admin},{Roles.Manager}")]
public class ReportsController(AppDbContext db) : ControllerBase
{
    private const int VietnamUtcOffset = 7; // DB lưu giờ UTC

    /// <summary>Doanh thu theo chi nhánh và theo ngày. Manager chỉ xem được chi nhánh của mình.</summary>
    [HttpGet("revenue")]
    public async Task<ActionResult<RevenueReportDto>> Revenue(DateOnly? from, DateOnly? to, int? branchId)
    {
        if (User.IsInRole(Roles.Manager))
        {
            if (!int.TryParse(User.FindFirst("branchId")?.Value, out var ownBranch)) return Forbid();
            branchId = ownBranch;
        }

        var end = to ?? DateOnly.FromDateTime(DateTime.UtcNow.AddHours(VietnamUtcOffset));
        var start = from ?? end.AddDays(-29);
        if (start > end) return Problem("Ngày bắt đầu phải trước ngày kết thúc.", statusCode: 400);

        var startUtc = start.ToDateTime(TimeOnly.MinValue).AddHours(-VietnamUtcOffset);
        var endUtc = end.AddDays(1).ToDateTime(TimeOnly.MinValue).AddHours(-VietnamUtcOffset);

        var orders = db.Orders.AsNoTracking()
            .Where(x => x.CreatedAt >= startUtc && x.CreatedAt < endUtc);
        if (branchId is not null) orders = orders.Where(x => x.BranchId == branchId);

        var branches = await orders
            .GroupBy(x => new { x.BranchId, x.Branch!.Name })
            .Select(g => new { g.Key.BranchId, g.Key.Name, Count = g.Count(), Revenue = g.Sum(x => x.TotalAmount) })
            .OrderByDescending(x => x.Revenue)
            .ToListAsync();

        var daily = await orders
            .GroupBy(x => x.CreatedAt.AddHours(VietnamUtcOffset).Date)
            .Select(g => new { Date = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
            .OrderBy(x => x.Date)
            .ToListAsync();

        return new RevenueReportDto(
            branches.Sum(x => x.Revenue),
            branches.Sum(x => x.Count),
            branches.Select(x => new BranchRevenueDto(x.BranchId, x.Name, x.Count, x.Revenue)).ToList(),
            daily.Select(x => new DailyRevenueDto(DateOnly.FromDateTime(x.Date), x.Revenue)).ToList());
    }
}
