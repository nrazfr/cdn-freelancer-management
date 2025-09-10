using Domain.Entities;
using Application.DTOs;

namespace Application.Mappers
{
    public static class FreelancerMapper
    {
        public static Freelancer ToEntity(FreelancerCreateDto dto)
        {
            return new Freelancer
            {
                Name = dto.Name,
                Username = dto.Username,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Skillsets = dto.Skillsets.Select(s => new Skillset { Name = s }).ToList(),
                Hobbies = dto.Hobbies.Select(h => new Hobby { Name = h }).ToList()
            };
        }

        public static void ApplyUpdate(Freelancer freelancer, FreelancerUpdateDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Name)) freelancer.Name = dto.Name;
            if (!string.IsNullOrEmpty(dto.Username)) freelancer.Username = dto.Username;
            if (!string.IsNullOrEmpty(dto.Email)) freelancer.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.PhoneNumber)) freelancer.PhoneNumber = dto.PhoneNumber;

            // Preserve IsArchived externally in endpoint logic

            // Replace Hobbies
            if (dto.Hobbies != null)
            {
                freelancer.Hobbies.Clear();
                foreach (var hobbyName in dto.Hobbies.Distinct())
                {
                    freelancer.Hobbies.Add(new Hobby { Name = hobbyName, FreelancerId = freelancer.Id });
                }
            }

            // Replace Skillsets
            if (dto.Skillsets != null)
            {
                freelancer.Skillsets.Clear();
                foreach (var skillName in dto.Skillsets.Distinct())
                {
                    freelancer.Skillsets.Add(new Skillset { Name = skillName, FreelancerId = freelancer.Id });
                }
            }
        }

        public static FreelancerResponseDto ToDto(Freelancer freelancer)
        {
            return new FreelancerResponseDto
            {
                Id = freelancer.Id,
                Name = freelancer.Name,
                Username = freelancer.Username,
                Email = freelancer.Email,
                PhoneNumber = freelancer.PhoneNumber,
                IsArchived = freelancer.IsArchived,
                Skillsets = freelancer.Skillsets.Select(s => s.Name).ToList(),
                Hobbies = freelancer.Hobbies.Select(h => h.Name).ToList()
            };
        }

        public static List<FreelancerResponseDto> ToDtoList(List<Freelancer> freelancers)
        {
            return freelancers.Select(ToDto).ToList();
        }
    }
}
