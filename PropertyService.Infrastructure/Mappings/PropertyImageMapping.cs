using CSharpFunctionalExtensions;
using PropertyService.Domain.Models;
using PropertyService.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PropertyService.Infrastructure.Mappings
{
    public static class PropertyImageMapping
    {
        public static Result<PropertyImage> ToDomain(this PropertyImageEntity entity)
        {
            return PropertyImage.EntityToDomain
                (
                    entity.Id,
                    entity.PropertyId,
                    entity.ImageUrl,
                    entity.IsMain,
                    entity.Position
                );
        }
        public static Result<PropertyImageEntity> ToEntity(this PropertyImage domain)
        {
            return new PropertyImageEntity
            {
                Id = domain.Id,
                PropertyId = domain.PropertyId,
                ImageUrl = domain.ImageUrl,
                IsMain = domain.IsMain,
                Position = domain.Position,
    
            };
        }
    }
}
