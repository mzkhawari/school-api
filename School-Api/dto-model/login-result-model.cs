using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dtoModel
{
    public class LoginResultModel
    {
        public string? UserRoleTitle { get; set; }
        public User? CurrentUser { get; set; }
        public TokenModel? Token { get; set; }
        public List<AccessItem>? AccessKey { get; set; }
        public Branch? BranchInfo { get; set; }
        public int FinanceYearId { get; set; }
    }
}
