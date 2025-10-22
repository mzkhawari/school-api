using SchoolApi.dbModel.Domain.Entities;
using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.domain.OfficeInfo
{
    public class UserTypeUser: BaseEntityField
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public int UserTypeId { get; set; }
        public UserType? UserType { get; set; }

    }
}
