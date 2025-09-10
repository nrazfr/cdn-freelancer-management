using Domain.Entities;

namespace API.Data
{
    public static class FreelancerSeed
    {
        public static List<Freelancer> Freelancers = new()
        {
            new Freelancer {
                Id = 1,
                Name = "Azfar Hakeem",
                Username = "azfar123",
                Email = "azfar@example.com",
                PhoneNumber = "0123456789",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 1, Name = "C#" },
                    new Skillset { Id = 2, Name = "SQL" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 1, Name = "Football" },
                    new Hobby { Id = 2, Name = "Guitar" }
                }
            },
            new Freelancer {
                Id = 2,
                Name = "Nureen Jaslina",
                Username = "jaslina_dev",
                Email = "jaslina@example.com",
                PhoneNumber = "0198765432",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 3, Name = "Java" },
                    new Skillset { Id = 4, Name = "Spring Boot" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 3, Name = "Cooking" }
                }
            },
            new Freelancer {
                Id = 3,
                Name = "Daniel Tan",
                Username = "dan_tan",
                Email = "daniel@example.com",
                PhoneNumber = "0112233445",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 5, Name = "Python" },
                    new Skillset { Id = 6, Name = "Django" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 4, Name = "Photography" }
                }
            },
            new Freelancer {
                Id = 4,
                Name = "Aisha Rahman",
                Username = "aisha_uiux",
                Email = "aisha@example.com",
                PhoneNumber = "0133344556",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 7, Name = "Figma" },
                    new Skillset { Id = 8, Name = "Adobe XD" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 5, Name = "Sketching" },
                    new Hobby { Id = 6, Name = "Traveling" }
                }
            },
            new Freelancer {
                Id = 5,
                Name = "Ravi Kumar",
                Username = "ravi_backend",
                Email = "ravi@example.com",
                PhoneNumber = "0145566778",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 9, Name = "Node.js" },
                    new Skillset { Id = 10, Name = "MongoDB" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 7, Name = "Cricket" }
                }
            },
            new Freelancer {
                Id = 6,
                Name = "Siti Noraini",
                Username = "noraini_data",
                Email = "noraini@example.com",
                PhoneNumber = "0156677889",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 11, Name = "R" },
                    new Skillset { Id = 12, Name = "Data Analysis" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 8, Name = "Reading" }
                }
            },
            new Freelancer {
                Id = 7,
                Name = "John Lee",
                Username = "johnlee_dev",
                Email = "john@example.com",
                PhoneNumber = "0167788990",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 13, Name = "ASP.NET Core" },
                    new Skillset { Id = 14, Name = "RESTful APIs" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 9, Name = "Gaming" }
                }
            },
            new Freelancer {
                Id = 8,
                Name = "Mei Ling",
                Username = "meiling_frontend",
                Email = "meiling@example.com",
                PhoneNumber = "0178899001",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 15, Name = "React" },
                    new Skillset { Id = 16, Name = "Tailwind CSS" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 10, Name = "Blogging" }
                }
            },
            new Freelancer {
                Id = 9,
                Name = "Ali Hassan",
                Username = "alihassan_dev",
                Email = "ali@example.com",
                PhoneNumber = "0189900112",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 17, Name = "PHP" },
                    new Skillset { Id = 18, Name = "Laravel" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 11, Name = "Fishing" }
                }
            },
            new Freelancer {
                Id = 10,
                Name = "Farah Zain",
                Username = "farahzain_ai",
                Email = "farah@example.com",
                PhoneNumber = "0190011223",
                Skillsets = new List<Skillset> {
                    new Skillset { Id = 19, Name = "TensorFlow" },
                    new Skillset { Id = 20, Name = "Machine Learning" }
                },
                Hobbies = new List<Hobby> {
                    new Hobby { Id = 12, Name = "Painting" }
                }
            }
        };
    }
}
