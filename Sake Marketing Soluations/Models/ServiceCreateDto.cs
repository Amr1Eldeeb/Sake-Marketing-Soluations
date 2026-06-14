namespace Sake_Marketing_Soluations.Models
{
    public class ServiceCreateDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public IFormFile Image { get; set; } = null!;
    }
}
