using System.ComponentModel.DataAnnotations;

namespace Sake_Marketing_Soluations.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; } = null!;
        [Required]

        public string SubTitle { get; set; } = null!;
        [Required]

        public string ImageUrl { get; set; } = null!;
    }
}
