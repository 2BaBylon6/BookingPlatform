using CSharpFunctionalExtensions;

namespace PropertyService.Domain.Models
{
    public class PropertyImage
    {
        public Guid Id { get; }

        public Guid PropertyId { get; }

        public string ImageUrl { get; }

        public bool IsMain { get; }

        public int Position { get; }

        private PropertyImage() { }

        private PropertyImage(Guid id, Guid propertyId,
            string imageUrl, bool isMain, int position)
        {
            Id = id;
            PropertyId = propertyId;
            ImageUrl = imageUrl;
            IsMain = isMain;
            Position = position;
        }

        public static Result<PropertyImage> Create
            (
                Guid propertyId, string imageUrl,
                bool isMain, int position
            )
        {
            if (Guid.Empty == propertyId)
                return Result.Failure<PropertyImage>("Не найдено объявление");

            if (string.IsNullOrWhiteSpace(imageUrl))
                return Result.Failure<PropertyImage>("Ссылка на изображение не может быть пустой");

            if (position < 0)
                return Result.Failure<PropertyImage>("Неккоректная позиция");

            return Result.Success(new PropertyImage(Guid.NewGuid(), propertyId, imageUrl, isMain, position));
        }

        public static Result<PropertyImage> EntityToDomain(
            Guid id, Guid propertyId,
            string imageUrl, bool isMain,
            int position)
        {
            return Result.Success
                (
                new PropertyImage
                (
                    id,propertyId,imageUrl,isMain, position
                    )
                );
        }
    }
}