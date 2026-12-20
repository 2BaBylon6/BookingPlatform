using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using PropertyService.Domain.Models;
using PropertyService.Infrastructure.Mappings;
using PropertyService.Infrastructure.Persistence;

namespace PropertyService.Infrastructure.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly AuthDbContext _context;

        public PropertyRepository(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<Property> GetById(Guid id)
        {
            var entity = await _context.Properties
                .AsNoTracking()
                .FirstOrDefaultAsync
                (x => x.Id == id
                &&
                x.IsDeleted != true);

            return PropertyMapping.ToDomain(entity).Value;
        }
        public async Task<Property> Add(Property property)
        {
            var entity = PropertyMapping.ToEntity(property);

            await _context.Properties.AddAsync(entity.Value);
            await _context.SaveChangesAsync();

            return PropertyMapping.ToDomain(entity.Value).Value;
        }
        public async Task<Result> UpdateAsync(Property property)
        {
            var entity = PropertyMapping.ToEntity(property);

            _context.Properties.Update(entity.Value);
            await _context.SaveChangesAsync();
            return Result.Success();
        }
        public async Task<bool> UpdateFieldsAsync(Guid id, string title,
            string description)
        {
            var rowsAffected = await _context.Properties.Where
                (x => x.Id == id
                &&
                x.IsDeleted != true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Title,
                                 x => title ?? x.Title)
                    .SetProperty(x => x.Description,
                                 x => description ?? x.Description)

                    );

            return rowsAffected > 0;

        }
        public async Task<Result> Delete(Property property)
        {
            var entity = PropertyMapping.ToEntity(property);
            entity.Value.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Result.Success();
        }
    }
}
