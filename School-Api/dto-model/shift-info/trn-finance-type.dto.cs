
using SchoolApi.dbModels.infrustructure.enums;

namespace SchoolApi.dtoModel.shiftInfo
{
    public class TransactionFinanceType
    {
        public TransferCashType TransferCashTypeId { get; set; }
        public int? FinanceMasterId { get; set; }

        public int? BranchId { get; set; }
        public int? BranchToId { get; set; }
    }
}