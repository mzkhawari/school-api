using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.schools;

namespace SchoolApi.dbModels.persistence.configuration;
public class PeriodDayConfig : IEntityTypeConfiguration<PeriodDay>
    {
        public void Configure(EntityTypeBuilder<PeriodDay> builder)
        {
            builder.Property<int>(p => p.Id);


            builder.HasOne(x => x.Period)
                   .WithMany()
                   .HasForeignKey(x => x.PeriodId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
