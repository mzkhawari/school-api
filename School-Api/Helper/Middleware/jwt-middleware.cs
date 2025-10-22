using System.Net;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.Helper.AttributeFilter;

namespace SchoolApi.Helper.Middleware;

public class JwtMiddleware
{
    private readonly RequestDelegate _next;

    public JwtMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context, ICrudEntityService<User> userService, ICrudEntityService<Branch> branchService, IJwtUtils jwtUtils)
    {
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        var userId = jwtUtils.ValidateToken(token, "id");
        var branchId = jwtUtils.ValidateToken(token, "branchId");
        var financeYearId = jwtUtils.ValidateToken(token, "financeYearId");
        if (userId != null)
        {
            // attach user to context on successful jwt validation
            context.Items["BranchId"] = branchId;
            context.Items["FinanceYearId"] = financeYearId;
            context.Items["User"] = userService.Get(d=>d.Id == userId.Value, null, "").FirstOrDefault();
            context.Items["BranchInfo"] = branchService.Get(d => d.Id == branchId.Value, null, "").FirstOrDefault();
        }
        else{
            context.Items["User"] = null;
            context.Items["BranchInfo"] = null;
            //context.Response.StatusCode = (int) HttpStatusCode.Unauthorized;
            //await context.Response.WriteAsJsonAsync(HttpStatusCode.Unauthorized);
        }
        await _next(context);
    }
}
