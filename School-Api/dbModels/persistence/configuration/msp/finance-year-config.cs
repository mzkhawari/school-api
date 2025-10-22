using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.msp;

namespace SchoolApi.dbModels.persistence.configuration.settingInfo;
    public class FinanceYearConfig : IEntityTypeConfiguration<FinanceYear>
    {
        public void Configure(EntityTypeBuilder<FinanceYear> builder)
        {
            builder.Property<int>(p => p.Id).UseIdentityColumn(1,1);
        }
    }
