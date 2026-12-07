using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace HelloLocal.Tests
{
    public class BookingAndReviewServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task BookingService_CrudWorksCorrectly()
        {
            using var context = CreateContext();
            var tour = new TourExperience { Title = "Center Tour", Description = "Walk", Price = 20m, LocalGuideId = 1 };
            context.TourExperiences.Add(tour);
            await context.SaveChangesAsync();

            var service = new BookingService(context);
            var booking = new Booking
            {
                TouristName = "Kristiyan",
                BookingDate = new DateTime(2026, 12, 10),
                TourExperienceId = tour.Id
            };

            await service.CreateAsync(booking);
            Assert.True(await service.ExistsAsync(booking.Id));
            Assert.Single(await service.GetAllAsync());

            booking.TouristName = "Updated Tourist";
            await service.UpdateAsync(booking);

            var fetched = await service.GetByIdAsync(booking.Id);
            Assert.NotNull(fetched);
            Assert.Equal("Updated Tourist", fetched!.TouristName);

            await service.DeleteAsync(booking.Id);
            Assert.False(await service.ExistsAsync(booking.Id));
        }

        [Fact]
        public async Task ReviewService_CreateGetAndAuthorizedDelete_WorksCorrectly()
        {
            using var context = CreateContext();
            var user = new IdentityUser { Id = "user-1", UserName = "test@hellolocal.bg" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new ReviewService(context);

            var review = new Review
            {
                TourExperienceId = 1,
                Rating = 5,
                Comment = "Great local experience!",
                UserId = user.Id
            };

            await service.CreateAsync(review);
            var reviews = (await service.GetByExperienceIdAsync(1)).ToList();
            Assert.Single(reviews);

            await service.DeleteAsync(review.Id, "other-user", isAdmin: false);
            Assert.Single(await service.GetByExperienceIdAsync(1));

            await service.DeleteAsync(review.Id, "other-user", isAdmin: true);
            Assert.Empty(await service.GetByExperienceIdAsync(1));
        }
    }
}