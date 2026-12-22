using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Api;

public class DatabaseExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DbUpdateException { InnerException: SqlException sql })
            return false;

        (int status, string message) = sql.Number switch
        {
            2601 or 2627 => (409, "This value is already used (for example email or phone)."),
            547 when HttpMethods.IsDelete(context.Request.Method)
                => (409, "Can't delete a clinic that still has doctors."),
            547 => (400, "The clinic id doesn't exist."),
            _ => (500, "A database error occurred.")
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = message }, cancellationToken);

        return true;
    }
}