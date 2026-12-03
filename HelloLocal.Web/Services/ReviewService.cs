using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace HelloLocal.Web.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext context;

        public ReviewService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Review>> GetByExperienceIdAsync(int experienceId)
        {
            return await context.Reviews
                .Include(r => r.User)
                .Where(r => r.TourExperienceId == experienceId)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task CreateAsync(Review review)
        {
            context.Reviews.Add(review);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string userId, bool isAdmin)
        {
            var review = await context.Reviews.FindAsync(id);
            if (review != null && (review.UserId == userId || isAdmin))
            {
                context.Reviews.Remove(review);
                await context.SaveChangesAsync();
            }
        }
    }
}