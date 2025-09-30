namespace BulletinBoardApi.Models
{
    public record Ad
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal? Price { get; init; }
        public string Category { get; init; } = "General";
        public double? Latitude { get; init; }
        public double? Longitude { get; init; }
        public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
        public string Owner { get; init; } = "anonymous";
    }
}
