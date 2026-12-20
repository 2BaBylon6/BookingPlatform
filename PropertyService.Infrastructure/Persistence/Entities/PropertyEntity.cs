using PropertyService.Domain.Enums;

namespace PropertyService.Infrastructure.Persistence.Entities
{
    public class PropertyEntity
    {
        public Guid Id { get; set; }

        public Guid OwnerId { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string City { get; set; }

        public decimal PricePerNight { get; set; }

        public int MaxGuests { get; set; }
        public PropertyStatus Status { get; set; }
        public DateTimeOffset CreatedAt{ get; set; }
        public List<PropertyImageEntity> Images { get; set; } = [];
        public bool IsDeleted { get; set; }
    }
}
