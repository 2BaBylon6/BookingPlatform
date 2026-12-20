using CSharpFunctionalExtensions;
using PropertyService.Domain.Models;
using PropertyService.Infrastructure.Persistence.Entities;


namespace PropertyService.Infrastructure.Mappings
{
   public static class PropertyMapping
    {
        public static Result<Property> ToDomain(this PropertyEntity entity) 
        {
            return Property.EntityToDomain
                (
                    entity.Id,
                    entity.OwnerId,
                    entity.Title,
                    entity.Description,
                    entity.City,
                    entity.PricePerNight,
                    entity.MaxGuests,
                    entity.Status,
                    entity.CreatedAt,
                    entity.Images.Select(i => i.ToDomain().Value).ToList(),
                    entity.IsDeleted

                );
        }

        public static Result<PropertyEntity> ToEntity(this Property domain)
        {
            return new PropertyEntity
            {
                Id = domain.Id,
                OwnerId = domain.OwnerId,
                Title = domain.Title,
                Description = domain.Description,
                City = domain.City,
                PricePerNight = domain.PricePerNight,
                MaxGuests = domain.MaxGuests,
                Status = domain.Status,
                CreatedAt = domain.CreatedAt,
                Images = domain.Images.Select(i => i.ToEntity().Value).ToList(),
                IsDeleted = domain.IsDeleted,
                
            };
        }
    }
}
