using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using Helusing.HelloLocal.Web.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HelloLocal.Web.Services
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext context;

        public BookingService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await context.Bookings
                .Include(b => b.Experience)
                .ToListAsync();
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await context.Bookings
                .Include(b => b.Experience)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task CreateAsync(Booking booking)
        {
            context.Bookings.Add(booking);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Booking booking)
        {
            context.Bookings.Update(booking);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var booking = await context.Bookings.FindAsync(id);
            if (booking != null)
            {
                context.Bookings.Remove(booking);
                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await context.Bookings.AnyAsync(b => b.Id == id);
        }
    }
}