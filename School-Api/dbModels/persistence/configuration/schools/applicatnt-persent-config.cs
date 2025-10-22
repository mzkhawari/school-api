using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.schools;

namespace SchoolApi.dbModels.persistence.configuration;
public class ApplicantPresentConfig : IEntityTypeConfiguration<ApplicantPersent>
    {
        public void Configure(EntityTypeBuilder<ApplicantPersent> builder)
        {
            builder.Property<int>(p => p.Id);
        }
    }
