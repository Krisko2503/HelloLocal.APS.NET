using System;
using System.Linq;
using System.Threading.Tasks;
using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace HelloLocal.Tests
{
    public class ServiceEdgeCaseTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task TourExperienceService_Pagination_ReturnsCorrectPage()
        {
            using var context = CreateContext();
            var service = new TourExperienceService(context);

            for (int i = 1; i <= 5; i++)
            {
                await service.CreateAsync(new TourExperience
                {
                    Title = $"Tour {i}",
                    Description = $"Description {i}",
                    Price = i * 10m,
                    LocalGuideId = 1
                });
            }

            var page2 = (await service.GetAllAsync(page: 2, pageSize: 2)).ToList();

            Assert.Equal(2, page2.Count);
            Assert.Equal("Tour 3", page2[0].Title);
            Assert.Equal("Tour 4", page2[1].Title);
        }

        [Fact]
        public async Task Services_ReturnNullOrFalse_ForNonExistentIds()
        {
            using var context = CreateContext();
            var categoryService = new CategoryService(context);
            var guideService = new LocalGuideService(context);
            var tourService = new TourExperienceService(context);
            var bookingService = new BookingService(context);

            Assert.Null(await categoryService.GetByIdAsync(999));
            Assert.Null(await guideService.GetByIdAsync(999));
            Assert.False(await guideService.ExistsAsync(999));
            Assert.Null(await tourService.GetByIdAsync(999));
            Assert.False(await tourService.ExistsAsync(999));
            Assert.Null(await bookingService.GetByIdAsync(999));
            Assert.False(await bookingService.ExistsAsync(999));

            await categoryService.DeleteAsync(999);
            await guideService.DeleteAsync(999);
            await tourService.DeleteAsync(999);
            await bookingService.DeleteAsync(999);
        }

        [Fact]
        public async Task ReviewService_AuthorCanDeleteOwnReview()
        {
            using var context = CreateContext();
            var user = new IdentityUser { Id = "author-1", UserName = "author@hellolocal.bg" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new ReviewService(context);
            var review = new Review
            {
                TourExperienceId = 10,
                Rating = 4,
                Comment = "Very nice city walk!",
                UserId = user.Id
            };

            await service.CreateAsync(review);
            await service.DeleteAsync(review.Id, user.Id, isAdmin: false);

            var remaining = await service.GetByExperienceIdAsync(10);
            Assert.Empty(remaining);
        }
    }
}