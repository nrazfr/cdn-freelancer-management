using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Mappers;
using System.ComponentModel.DataAnnotations;

namespace API.Endpoints
{
    public static class FreelancerEndpoints
    {
        public static void MapFreelancerEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/freelancers");

            // GET active freelancers
            group.MapGet("/", async ([FromServices] AppDbContext db, int page = 1, int pageSize = 10) =>
            {
                if (page <= 0 || pageSize <= 0)
                    return Results.BadRequest("Page and pageSize must be positive integers.");

                var totalCount = await db.Freelancers.CountAsync(f => !f.IsArchived);
                var freelancers = await db.Freelancers
                    .Where(f => !f.IsArchived)
                    .Include(f => f.Skillsets)
                    .Include(f => f.Hobbies)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var dtoList = FreelancerMapper.ToDtoList(freelancers);

                var response = new
                {
                    totalCount,
                    page,
                    pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    data = dtoList
                };

                return Results.Ok(response);
            });

            // GET archived freelancers
            group.MapGet("/archived", async ([FromServices] AppDbContext db, int page = 1, int pageSize = 10) =>
            {
                if (page <= 0 || pageSize <= 0)
                    return Results.BadRequest("Page and pageSize must be positive integers.");

                var totalCount = await db.Freelancers.CountAsync(f => f.IsArchived);
                var freelancers = await db.Freelancers
                    .Where(f => f.IsArchived)
                    .Include(f => f.Skillsets)
                    .Include(f => f.Hobbies)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var dtoList = FreelancerMapper.ToDtoList(freelancers);

                var response = new
                {
                    totalCount,
                    page,
                    pageSize,
                    totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    data = dtoList
                };

                return Results.Ok(response);
            });

            // GET freelancer by ID
            group.MapGet("/{id}", async (int id, [FromServices] AppDbContext db) =>
            {
                var freelancer = await db.Freelancers
                    .Include(f => f.Skillsets)
                    .Include(f => f.Hobbies)
                    .FirstOrDefaultAsync(f => f.Id == id);

                return freelancer != null
                    ? Results.Ok(FreelancerMapper.ToDto(freelancer))
                    : Results.NotFound();
            });

            // POST create freelancer
            group.MapPost("/", async ([FromServices] AppDbContext db, [FromBody] FreelancerCreateDto dto) =>
            {
                var validationContext = new ValidationContext(dto);
                Validator.ValidateObject(dto, validationContext, validateAllProperties: true);

                var freelancer = FreelancerMapper.ToEntity(dto);
                db.Freelancers.Add(freelancer);
                await db.SaveChangesAsync();

                return Results.Created($"/freelancers/{freelancer.Id}", FreelancerMapper.ToDto(freelancer));
            });

            // PATCH archive freelancer
            group.MapPatch("/{id}/archive", async (int id, [FromServices] AppDbContext db) =>
            {
                var freelancer = await db.Freelancers
                    .Include(f => f.Skillsets)
                    .Include(f => f.Hobbies)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (freelancer == null) return Results.NotFound();

                freelancer.IsArchived = true;
                await db.SaveChangesAsync();

                return Results.Ok(FreelancerMapper.ToDto(freelancer));
            });

            // PATCH unarchive freelancer
            group.MapPatch("/{id}/unarchive", async (int id, [FromServices] AppDbContext db) =>
            {
                var freelancer = await db.Freelancers
                    .Include(f => f.Skillsets)
                    .Include(f => f.Hobbies)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (freelancer == null) return Results.NotFound();

                freelancer.IsArchived = false;
                await db.SaveChangesAsync();

                return Results.Ok(FreelancerMapper.ToDto(freelancer));
            });

            // GET search freelancers
            group.MapGet("/search", async (string query, [FromServices] AppDbContext db) =>
            {
                if (string.IsNullOrWhiteSpace(query))
                    return Results.BadRequest("Query cannot be empty.");

                query = query.ToLower();

                var results = await db.Freelancers
                    .Where(f =>
                        EF.Functions.ILike(f.Username, $"%{query}%") ||
                        EF.Functions.ILike(f.Email, $"%{query}%") ||
                        EF.Functions.ILike(f.Name, $"%{query}%"))
                    .Include(f => f.Skillsets)
                    .Include(f => f.Hobbies)
                    .ToListAsync();

                var dtoList = FreelancerMapper.ToDtoList(results);
                return Results.Ok(dtoList);
            });

            // PUT update freelancer (preserve IsArchived)
            group.MapPut("/{id}", async ([FromServices] AppDbContext db, int id, [FromBody] FreelancerUpdateDto dto) =>
            {
                var context = new ValidationContext(dto);
                Validator.ValidateObject(dto, context, validateAllProperties: true);

                var freelancer = await db.Freelancers
                    .Include(f => f.Hobbies)
                    .Include(f => f.Skillsets)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (freelancer == null) return Results.NotFound();

                var originalIsArchived = freelancer.IsArchived;

                FreelancerMapper.ApplyUpdate(freelancer, dto);
                freelancer.IsArchived = originalIsArchived;

                await db.SaveChangesAsync();

                return Results.Ok(FreelancerMapper.ToDto(freelancer));
            });

            // DELETE freelancer
            group.MapDelete("/{id}", async ([FromServices] AppDbContext db, int id) =>
            {
                var freelancer = await db.Freelancers.FindAsync(id);
                if (freelancer == null) return Results.NotFound();

                db.Freelancers.Remove(freelancer);
                await db.SaveChangesAsync();

                return Results.NoContent();
            });
        }
    }
}
