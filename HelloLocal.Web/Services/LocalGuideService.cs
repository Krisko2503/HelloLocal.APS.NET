using System.Collections.Generic;
using System.Threading.Tasks;
using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloLocal.Web.Services
{
    public class LocalGuideService : ILocalGuideService
    {
        private readonly ApplicationDbContext context;

        public LocalGuideService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<LocalGuide>> GetAllAsync()
        {
            return await context.LocalGuides.ToListAsync();
        }

        public async Task<LocalGuide?> GetByIdAsync(int id)
        {
            return await context.LocalGuides
                .Include(g => g.Experiences)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task CreateAsync(LocalGuide guide)
        {
            context.LocalGuides.Add(guide);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(LocalGuide guide)
        {
            context.LocalGuides.Update(guide);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var guide = await context.LocalGuides.FindAsync(id);
            if (guide != null)
            {
                context.LocalGuides.Remove(guide);
                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await context.LocalGuides.AnyAsync(g => g.Id == id);
        }
    }
}