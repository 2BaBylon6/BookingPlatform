using CSharpFunctionalExtensions;
using PropertyService.Domain.Models;
using PropertyService.Infrastructure.Persistence.Entities;


namespace PropertyService.Infrastructure.Mappings
{
   public static class PropertyMapping
    {
        public static Result<Property> ToDomain(PropertyEntity entity) 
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
                    PropertyImageEntity.ToDomain(entity.Images)
                    
                );
        }

        public static Result<PropertyEntity> ToEntity(Property property)
        {
            return new PropertyEntity
            {
                            
            };
        }
    }
}
