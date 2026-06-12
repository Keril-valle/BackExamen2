namespace LibraryService.WebAPI.DTOs
{
    public class CreateFraudDto
    {
        public string ImpostorDetails { get; set; } = string.Empty;
        public string? ContactInfo { get; set; }
        public string? Comments { get; set; }
    }
}
