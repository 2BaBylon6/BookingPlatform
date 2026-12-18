using CSharpFunctionalExtensions;

namespace PropertyService.Domain.Models
{

    public class Property
    {
        private const int MinLength = 6;
        public Guid Id { get; }

        public Guid OwnerId { get; }

        public string Title { get; }

        public string Description { get; }

        public string City { get; }

        public decimal PricePerNight { get; }

        public int MaxGuests { get; }
        public bool Status { get; }
        public DateTimeOffset CreatedAt { get; }
        public List<PropertyImage> Images { get; private set; } = [];
        private Property() { }

        private Property(Guid id, Guid ownerId,
            string title, string description,
            string city, decimal price,
            int maxGuests, bool status,
            DateTimeOffset createdAt,
            List<PropertyImage> image)
        {
            Id = id;
            OwnerId = ownerId;
            Title = title;
            Description = description;
            City = city;
            PricePerNight = price;
            MaxGuests = maxGuests;
            CreatedAt = createdAt;
            Images = image;
        }

        public static Result<Property> Create
            (
            Guid ownerID, string title,
            string description, string city,
            decimal price, int maxGuests,
            List<PropertyImage> images
            )
        {
            if (string.IsNullOrEmpty(title))
                return Result.Failure<Property>("Заголовок не может быть пустым");

            if (string.IsNullOrEmpty(description) || description.Length > MinLength)
                return Result.Failure<Property>($"Описание не может быть пустым " +
                    $"или короче чем {MinLength}");

            if (string.IsNullOrEmpty(city))
                return Result.Failure<Property>("Город должен быть заполнен");

            if (price < 0)
                return Result.Failure<Property>("Цена не может быть отрицательной");

            if (maxGuests < 0)
                return Result.Failure<Property>("Вместимость не может быть отрицательной");

            return Result.Success(new Property(Guid.NewGuid(), ownerID, title,
                description, city, price, maxGuests, true, DateTimeOffset.UtcNow, images));
        }

        public static Result<Property> EntityToDomain(
            Guid id, Guid ownerId,
            string title, string description,
            string city, decimal price, int maxGuests,
            bool stasus, DateTimeOffset createdAt, List<PropertyImage> images)
        {
            return Result.Success
                (
                new Property
                (
                    id,ownerId,title, description, city, price,
                    maxGuests,stasus, createdAt, images
                )
                );
        }
    }
}
