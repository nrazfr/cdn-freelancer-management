namespace Domain.Entities
{
    public class Skillset
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int FreelancerId { get; set; } // foreign key reference
        //public Freelancer Freelancer { get; set; } = null!;
    }
}