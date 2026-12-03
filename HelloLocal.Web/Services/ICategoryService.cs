using System.Collections.Generic;
using System.Threading.Tasks;
using HelloLocal.Web.Models;

namespace HelloLocal.Web.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task CreateAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
    }
}