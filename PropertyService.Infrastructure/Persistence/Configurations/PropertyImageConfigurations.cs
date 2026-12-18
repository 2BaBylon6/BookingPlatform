using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyService.Infrastructure.Persistence.Entities;

namespace PropertyService.Infrastructure.Persistence.Configurations
{
    public class PropertyImageConfigurations : IEntityTypeConfiguration<PropertyEntity>
    {
        public void Configure(EntityTypeBuilder<PropertyEntity> builder)
        {
            builder.HasKey(x => x.Id);
        }
    }
}
