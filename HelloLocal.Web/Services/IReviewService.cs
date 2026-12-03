using System.Collections.Generic;
using System.Threading.Tasks;
using HelloLocal.Web.Models;

namespace HelloLocal.Web.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetByExperienceIdAsync(int experienceId);
        Task CreateAsync(Review review);
        Task DeleteAsync(int id, string userId, bool isAdmin);
    }
}