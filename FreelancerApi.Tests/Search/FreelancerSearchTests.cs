using Xunit;
using Domain.Entities;

public class FreelancerSearchTests
{
    [Fact]
    public void Search_ByName_ShouldReturnMatch()
    {
        var query = "aiman";

        var freelancers = new List<Freelancer>
        {
            new()
            {
                Id = 1,
                Name = "Aiman",
                Username = "aiman123",
                Email = "aiman@example.com",
                PhoneNumber = "0123456789",
                IsArchived = false,
                Skillsets = new List<Skillset>
                {
                    new() { Name = "React" },
                    new() { Name = "C#" }
                },
                Hobbies = new List<Hobby>
                {
                    new() { Name = "Gaming" },
                    new() { Name = "Reading" }
                }
            },
            new()
            {
                Id = 2,
                Name = "Bob",
                Username = "bobby",
                Email = "bob@example.com",
                PhoneNumber = "0198765432",
                IsArchived = false,
                Skillsets = new List<Skillset>
                {
                    new() { Name = "Python" }
                },
                Hobbies = new List<Hobby>
                {
                    new() { Name = "Cooking" }
                }
            }
        };

        var result = freelancers.Where(f =>
            f.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            f.Email.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            f.Username.Contains(query, StringComparison.OrdinalIgnoreCase)
        ).ToList();

        Assert.Single(result);
        Assert.Equal("Aiman", result[0].Name);
    }

    [Fact]
    public void Search_ShouldExcludeArchivedFreelancers()
    {
        var query = "aiman";

        var freelancers = new List<Freelancer>
        {
            new()
            {
                Id = 1,
                Name = "Aiman",
                Username = "aiman123",
                Email = "aiman@example.com",
                PhoneNumber = "0123456789",
                IsArchived = true // ❌ Archived
            },
            new()
            {
                Id = 2,
                Name = "Aiman",
                Username = "aiman456",
                Email = "aiman2@example.com",
                PhoneNumber = "0112233445",
                IsArchived = false // ✅ Active
            }
        };

        var result = freelancers
            .Where(f =>
                !f.IsArchived &&
                (f.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 f.Email.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 f.Username.Contains(query, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        Assert.Single(result);
        Assert.Equal("aiman456", result[0].Username);
    }

    [Fact]
    public void Search_BySkillOrHobby_ShouldReturnMatch()
    {
        var query = "React";

        var freelancers = new List<Freelancer>
        {
            new()
            {
                Id = 1,
                Name = "Aiman",
                Username = "aiman123",
                Email = "aiman@example.com",
                PhoneNumber = "0123456789",
                IsArchived = false,
                Skillsets = new List<Skillset>
                {
                    new() { Name = "React" },
                    new() { Name = "C#" }
                },
                Hobbies = new List<Hobby>
                {
                    new() { Name = "Gaming" }
                }
            },
            new()
            {
                Id = 2,
                Name = "Bob",
                Username = "bobby",
                Email = "bob@example.com",
                PhoneNumber = "0198765432",
                IsArchived = false,
                Skillsets = new List<Skillset>
                {
                    new() { Name = "Python" }
                },
                Hobbies = new List<Hobby>
                {
                    new() { Name = "Cooking" }
                }
            }
        };

        var result = freelancers
            .Where(f =>
                !f.IsArchived &&
                (f.Skillsets.Any(s => s.Name.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                 f.Hobbies.Any(h => h.Name.Contains(query, StringComparison.OrdinalIgnoreCase))))
            .ToList();

        Assert.Single(result);
        Assert.Equal("aiman123", result[0].Username);
    }
}
