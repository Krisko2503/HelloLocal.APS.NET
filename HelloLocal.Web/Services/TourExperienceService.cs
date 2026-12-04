using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloLocal.Web.Services
{
    public class TourExperienceService : ITourExperienceService
    {
        private readonly ApplicationDbContext context;

        public TourExperienceService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<TourExperience>> GetAllAsync(string? searchTerm = null, decimal? maxPrice = null, int? categoryId = null, int page = 1, int pageSize = 6)
        {
            var query = context.TourExperiences
                .Include(t => t.Category)
                .Include(t => t.Reviews)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(t => t.Title.Contains(searchTerm) || t.Description.Contains(searchTerm));
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(t => t.Price <= maxPrice.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            return await query
                .OrderBy(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(string? searchTerm = null, decimal? maxPrice = null, int? categoryId = null)
        {
            var query = context.TourExperiences.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(t => t.Title.Contains(searchTerm) || t.Description.Contains(searchTerm));
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(t => t.Price <= maxPrice.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            return await query.CountAsync();
        }

        public async Task<TourExperience?> GetByIdAsync(int id)
        {
            return await context.TourExperiences
                .Include(t => t.Category)
                .Include(t => t.Reviews)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CreateAsync(TourExperience experience)
        {
            context.TourExperiences.Add(experience);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TourExperience experience)
        {
            context.TourExperiences.Update(experience);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var experience = await context.TourExperiences.FindAsync(id);
            if (experience != null)
            {
                context.TourExperiences.Remove(experience);
                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await context.TourExperiences.AnyAsync(t => t.Id == id);
        }
    }
}