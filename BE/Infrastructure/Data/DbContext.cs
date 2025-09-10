using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Freelancer> Freelancers { get; set; }
        public DbSet<Skillset> Skillsets { get; set; }
        public DbSet<Hobby> Hobbies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Freelancers
            modelBuilder.Entity<Freelancer>().HasData(
                new Freelancer { Id = 1, Name = "Alice", Username = "alice01", Email = "alice@example.com", PhoneNumber = "0123456789", IsArchived = false },
                new Freelancer { Id = 2, Name = "Bob", Username = "bob02", Email = "bob@example.com", PhoneNumber = "0987654321", IsArchived = false },
                new Freelancer { Id = 3, Name = "Ahmad Faiz", Username = "faiz03", Email = "faiz.ahmad@example.com", PhoneNumber = "0111234567", IsArchived = false },
                new Freelancer { Id = 4, Name = "Tan Wei Ling", Username = "weiling04", Email = "weiling.tan@example.com", PhoneNumber = "0128765432", IsArchived = false },
                new Freelancer { Id = 5, Name = "Rajesh Kumar", Username = "rajesh05", Email = "rajesh.kumar@example.com", PhoneNumber = "0133344556", IsArchived = false },
                new Freelancer { Id = 6, Name = "Nur Aisyah", Username = "aisyah06", Email = "aisyah.nur@example.com", PhoneNumber = "0144455667", IsArchived = false },
                new Freelancer { Id = 7, Name = "Chong Kah Mun", Username = "kahmun07", Email = "kahmun.chong@example.com", PhoneNumber = "0179988776", IsArchived = false },
                new Freelancer { Id = 8, Name = "Siti Zulaikha", Username = "zulaikha08", Email = "zulaikha.siti@example.com", PhoneNumber = "0182233445", IsArchived = false },
                new Freelancer { Id = 9, Name = "Arun Maniam", Username = "arun09", Email = "arun.maniam@example.com", PhoneNumber = "0161122334", IsArchived = false },
                new Freelancer { Id = 10, Name = "Lim Mei Yen", Username = "meiyen10", Email = "meiyen.lim@example.com", PhoneNumber = "0198877665", IsArchived = false },
                new Freelancer { Id = 11, Name = "Muhammad Danish", Username = "danish11", Email = "danish.muhammad@example.com", PhoneNumber = "0104455667", IsArchived = false },
                new Freelancer { Id = 12, Name = "Priya Sharma", Username = "priya12", Email = "priya.sharma@example.com", PhoneNumber = "0115566778", IsArchived = false }
            );

            // Skillsets
            modelBuilder.Entity<Skillset>().HasData(
                new Skillset { Id = 1, Name = "C#", FreelancerId = 1 },
                new Skillset { Id = 2, Name = "React", FreelancerId = 1 },
                new Skillset { Id = 3, Name = "Java", FreelancerId = 2 },
                new Skillset { Id = 4, Name = "Python", FreelancerId = 3 },
                new Skillset { Id = 5, Name = "SQL", FreelancerId = 3 },
                new Skillset { Id = 6, Name = "UI/UX Design", FreelancerId = 4 },
                new Skillset { Id = 7, Name = "HTML/CSS", FreelancerId = 4 },
                new Skillset { Id = 8, Name = "Java Spring Boot", FreelancerId = 5 },
                new Skillset { Id = 9, Name = "Oracle DB", FreelancerId = 5 },
                new Skillset { Id = 10, Name = "Flutter", FreelancerId = 6 },
                new Skillset { Id = 11, Name = "Firebase", FreelancerId = 6 },
                new Skillset { Id = 12, Name = "PHP Laravel", FreelancerId = 7 },
                new Skillset { Id = 13, Name = "MySQL", FreelancerId = 7 },
                new Skillset { Id = 14, Name = "Node.js", FreelancerId = 8 },
                new Skillset { Id = 15, Name = "MongoDB", FreelancerId = 8 },
                new Skillset { Id = 16, Name = "Data Analysis", FreelancerId = 9 },
                new Skillset { Id = 17, Name = "Power BI", FreelancerId = 9 },
                new Skillset { Id = 18, Name = "Vue.js", FreelancerId = 10 },
                new Skillset { Id = 19, Name = "Nuxt.js", FreelancerId = 10 },
                new Skillset { Id = 20, Name = "C++", FreelancerId = 11 },
                new Skillset { Id = 21, Name = "Embedded Systems", FreelancerId = 11 },
                new Skillset { Id = 22, Name = "Project Management", FreelancerId = 12 },
                new Skillset { Id = 23, Name = "Agile/Scrum", FreelancerId = 12 }
            );

            // Hobbies
            modelBuilder.Entity<Hobby>().HasData(
                new Hobby { Id = 1, Name = "Gaming", FreelancerId = 1 },
                new Hobby { Id = 2, Name = "Reading", FreelancerId = 2 },
                new Hobby { Id = 3, Name = "Cycling", FreelancerId = 3 },
                new Hobby { Id = 4, Name = "Cooking", FreelancerId = 4 },
                new Hobby { Id = 5, Name = "Badminton", FreelancerId = 5 },
                new Hobby { Id = 6, Name = "Traveling", FreelancerId = 6 },
                new Hobby { Id = 7, Name = "Photography", FreelancerId = 7 },
                new Hobby { Id = 8, Name = "Hiking", FreelancerId = 8 },
                new Hobby { Id = 9, Name = "Music", FreelancerId = 9 },
                new Hobby { Id = 10, Name = "Dancing", FreelancerId = 10 },
                new Hobby { Id = 11, Name = "Football", FreelancerId = 11 },
                new Hobby { Id = 12, Name = "Yoga", FreelancerId = 12 }
            );
        }
    }
}
