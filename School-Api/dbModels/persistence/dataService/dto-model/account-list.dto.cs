using SchoolApi.dbModel.Domain.Entities;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;

namespace exchange_app.dbModels.application.Models
{
    public class AccountListDto //: BaseEntityField
    {
        public int Id { get; set; }
        public required string AccountNo { get; set; }
        public string? Job { get; set; }
        public DateTime? dateBrith { get; set; }
        public string? PicUrlAvatar { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FatherName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? IdentityTypeTitle { get; set; }
        public string? IdentityNo { get; set; }
        public string? GenderTitle { get; set; }
        public string? AccountStatusTitle { get; set; }
        public string? AccountTypeTitle { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public string? AttachmentFile { get; set; } // save as Json address file array
        public AccountType AccountTypeId { get; set; }

        public bool IsCheckPunishment { get; set; }
        public int? BranchConfirmId { get; set; }
        public Branch? BranchConfirm { get; set; }



        public int? BranchId { get; set; }
        public Branch? Branch { get; set; }


        public int? CityId { get; set; }
        public CountryProvinceCity? City { get; set; }
        public int? ProvinceId { get; set; }
        public CountryProvinceCity? Province { get; set; }

        public string? accountStatusTitle { get; set; }
        public string FullAccount { get { return $"{AccountNo}-{FullName}"; } }
        public string FullName { get { return $"{FullName}"; } }

    }
}
