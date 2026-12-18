namespace PropertyService.Infrastructure.Persistence.Entities
{
    public class PropertyImageEntity
    {
        public Guid Id { get;  set; }

        public Guid PropertyId { get;  set; }

        public string ImageUrl { get;  set; }

        public bool IsMain { get;  set; }

        public int Position { get;  set; }

    }
}
