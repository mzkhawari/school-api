using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.persistence.configuration;
    public class CountryProvinceCityConfig : IEntityTypeConfiguration<CountryProvinceCity>
    {
        public void Configure(EntityTypeBuilder<CountryProvinceCity> builder)
        {
            builder.Property<int>(p => p.Id);
        }
    }
