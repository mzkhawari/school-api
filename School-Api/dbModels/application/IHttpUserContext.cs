namespace SchoolApi.dbModels.application;

public interface IHttpUserContext
{
    string? GetCurrentUserId();
    string? GetCurrentUserUserName();
    string? GetCurrentUserEmail();
    string? GetCurrentUserPhoto();


}
