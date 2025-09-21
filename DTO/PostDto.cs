namespace soft98Asp.DTO
{
    public class PostDto
    {
        public required string headText { get; set; }
        public required string title { get; set; }
        public string? feature1 { get; set; }
        public string? feature2 { get; set; }
        public string? feature3 { get; set; }
        public string? feature4 { get; set; }
        public string? feature5 { get; set; }
        public required string imageUrl { get; set; }
    }
}
