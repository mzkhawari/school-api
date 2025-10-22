using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dtoModel;
    public class ChangePassword
    {
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? NewPasswordConfirm { get; set; }
    }

    public class ChangePasswordAdmin
    {
        public int CurrentUserId { get; set; }
        public string? NewPassword { get; set; }
        public string? NewPasswordConfirm { get; set; }
    }
