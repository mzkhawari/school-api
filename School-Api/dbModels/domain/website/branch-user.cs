using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.domain.msp;
    public class BranchUser 
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public int? BranchId { get; set; }
        public Branch? Branch { get; set; }

    }
