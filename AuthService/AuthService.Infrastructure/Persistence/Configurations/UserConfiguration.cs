using Domain.Enums;
using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(a => a.Email).IsRequired();
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.AvatarUrl);
            builder.ComplexProperty(a => a.FullName, b =>
            {
                b.IsRequired();
                b.Property(a => a.FirstName).IsRequired();
                b.Property(a => a.SecondName);
                b.Property(a => a.LastName).IsRequired();
                
            });
            builder.ComplexProperty(a => a.PhoneNumber, b =>
            {
                b.IsRequired();
                b.Property(a => a.Number).IsRequired();
            });
            builder.Property(u => u.City).IsRequired();
            builder.Property(u => u.Role)
     .IsRequired()
     .HasDefaultValue(UserRole.User);
            builder.Property(a => a.CreatedAt).IsRequired(); 
        }
    }
}
