namespace Helusing System.Collections.Generic;
using global::HelloLocal.Web.Models;
using HelloLocal.Web.Models;
using System.Threading.Tasks;

namespace HelloLocal.Web.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(int id);
        Task CreateAsync(Booking booking);
        Task UpdateAsync(Booking booking);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}