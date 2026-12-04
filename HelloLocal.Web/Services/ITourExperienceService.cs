using System.Collections.Generic;
using System.Threading.Tasks;
using HelloLocal.Web.Models;

namespace HelloLocal.Web.Services
{
    public interface ITourExperienceService
    {
        Task<IEnumerable<TourExperience>> GetAllAsync(string? searchTerm = null, decimal? maxPrice = null, int? categoryId = null, int page = 1, int pageSize = 6);
        Task<int> GetTotalCountAsync(string? searchTerm = null, decimal? maxPrice = null, int? categoryId = null);
        Task<TourExperience?> GetByIdAsync(int id);
        Task CreateAsync(TourExperience experience);
        Task UpdateAsync(TourExperience experience);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}