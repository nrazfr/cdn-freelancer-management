using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class FreelancerUpdateDto
    {
        public string? Name { get; set; }
        public string? Username { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool? IsArchived { get; set; }
        public List<string>? Skillsets { get; set; }
        public List<string>? Hobbies { get; set; }
        // Add other properties as needed for updating a freelancer
    }
}