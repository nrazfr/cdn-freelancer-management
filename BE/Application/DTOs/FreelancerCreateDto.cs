using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class FreelancerCreateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        public List<string> Skillsets { get; set; } = new();
        public List<string> Hobbies { get; set; } = new();
    }

}