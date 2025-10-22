
using SchoolApi.dbModels.application;
using Microsoft.Extensions.Caching.Memory;

namespace SchoolApi.dbModels.persistence;

public  class HttpContextUser:IHttpUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    public HttpContextUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
   
    public string? GetCurrentUserId()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirst("Id")?.Value;
    }

    public string? GetCurrentUserUserName()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirst("UserName")?.Value;
    }


    public string? GetCurrentUserPhoto()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirst("UserPhoto")?.Value;
    }

    public string? GetCurrentUserEmail()
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirst("Email")?.Value;
    }
}

