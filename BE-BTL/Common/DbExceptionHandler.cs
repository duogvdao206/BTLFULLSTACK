using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace TraSua.Api.Common;

/// <summary>Đổi lỗi ràng buộc của SQL Server thành thông báo 409 dễ hiểu.</summary>
public class DbExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var message = exception switch
        {
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } }
                => "Dữ liệu bị trùng (tên đã tồn tại).",
            DbUpdateException { InnerException: SqlException { Number: 547 } }
                => "Dữ liệu đang được sử dụng hoặc tham chiếu không tồn tại.",
            // EF chặn xóa ngay trên bộ nhớ khi bản ghi con đang được theo dõi
            InvalidOperationException e when e.Message.Contains("association")
                => "Dữ liệu đang được sử dụng.",
            _ => null
        };
        if (message is null) return false; // lỗi khác -> 500 mặc định

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        await context.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = 409, Detail = message }, ct);
        return true;
    }
}
