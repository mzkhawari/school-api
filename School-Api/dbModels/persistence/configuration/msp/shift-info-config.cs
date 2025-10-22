using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.msp;

namespace SchoolApi.dbModels.persistence.configuration.msp;
    public class ShiftInfoConfig : IEntityTypeConfiguration<ShiftInfo>
    {
        public void Configure(EntityTypeBuilder<ShiftInfo> builder)
        {
            builder.Property<int>(p => p.Id);

            
            
            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.NoAction);

              builder.HasOne(x => x.Branch)
                     .WithMany()
                     .HasForeignKey(x => x.BranchId)
                     .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.UserConfirm)
            .WithMany()
            .HasForeignKey(x => x.UserConfirmId)
            .OnDelete(DeleteBehavior.NoAction);

    }
    }
