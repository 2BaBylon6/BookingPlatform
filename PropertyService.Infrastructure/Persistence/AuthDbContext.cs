using Microsoft.EntityFrameworkCore;
using PropertyService.Infrastructure.Persistence.Entities;


namespace PropertyService.Infrastructure.Persistence
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {

        }
        public DbSet<PropertyEntity> Properties => Set<PropertyEntity>();
        public DbSet<PropertyImageEntity> Images => Set<PropertyImageEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
               typeof(AuthDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
