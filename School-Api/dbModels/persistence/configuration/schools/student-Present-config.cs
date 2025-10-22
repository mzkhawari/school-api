using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.schools;

namespace SchoolApi.dbModels.persistence.configuration;
public class StudentPresentConfig : IEntityTypeConfiguration<StudentPresent>
    {
        public void Configure(EntityTypeBuilder<StudentPresent> builder)
        {
            builder.Property<int>(p => p.Id);
        }
    }
