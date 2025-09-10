namespace Domain.Entities
{
    public class Freelancer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public List<Skillset> Skillsets { get; set; } = new();
        public List<Hobby> Hobbies { get; set; } = new();
        public bool IsArchived { get; set; } = false;
    }

}
