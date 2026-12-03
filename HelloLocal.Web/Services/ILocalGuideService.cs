using System.Collections.Generic;
using System.Threading.Tasks;
using HelloLocal.Web.Models;

namespace HelloLocal.Web.Services
{
    public interface ILocalGuideService
    {
        Task<IEnumerable<LocalGuide>> GetAllAsync();
        Task<LocalGuide?> GetByIdAsync(int id);
        Task CreateAsync(LocalGuide guide);
        Task UpdateAsync(LocalGuide guide);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}