using Microsoft.EntityFrameworkCore;
using PropertyService.Domain.Models;
using PropertyService.Infrastructure.Persistence;

namespace PropertyService.Infrastructure.Repositories
{
    public class PropertyRepository
    {
        private readonly AuthDbContext _context;

        public PropertyRepository(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<Property> GetById(Guid id)
        {
            var entity = await _context.Properties
                .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            
        }
    }
}
