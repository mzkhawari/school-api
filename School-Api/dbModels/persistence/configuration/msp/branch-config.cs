using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.msp;

namespace SchoolApi.dbModels.persistence.configuration.settingInfo;
    public class BranchConfig : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.Property<int>(p => p.Id);

            builder.HasOne(x => x.Province)
                   .WithMany()
                   .HasForeignKey(x => x.ProvinceId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.City)
                   .WithMany()
                   .HasForeignKey(x => x.CityId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.NoAction);

        }
    }
