using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace HelloLocal.Tests
{
    public class TourExperienceServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetAllAsync_FiltersBySearchMaxPriceAndCategory()
        {
            using var context = CreateContext();
            var category1 = new Category { Name = "Photo" };
            var category2 = new Category { Name = "Food" };
            context.Categories.AddRange(category1, category2);
            await context.SaveChangesAsync();

            var service = new TourExperienceService(context);
            await service.CreateAsync(new TourExperience { Title = "City Photo Walk", Description = "Best spots", Price = 30m, LocalGuideId = 1, CategoryId = category1.Id });
            await service.CreateAsync(new TourExperience { Title = "Expensive Photo Tour", Description = "VIP", Price = 100m, LocalGuideId = 1, CategoryId = category1.Id });
            await service.CreateAsync(new TourExperience { Title = "Street Food", Description = "Tasting", Price = 20m, LocalGuideId = 1, CategoryId = category2.Id });

            var filtered = (await service.GetAllAsync(searchTerm: "Photo", maxPrice: 50m, categoryId: category1.Id)).ToList();
            var count = await service.GetTotalCountAsync(searchTerm: "Photo", maxPrice: 50m, categoryId: category1.Id);

            Assert.Single(filtered);
            Assert.Equal(1, count);
            Assert.Equal("City Photo Walk", filtered[0].Title);
        }

        [Fact]
        public async Task GetByIdUpdateExistsAndDeleteAsync_WorksCorrectly()
        {
            using var context = CreateContext();
            var service = new TourExperienceService(context);

            var tour = new TourExperience { Title = "Old Title", Description = "Walk", Price = 15m, LocalGuideId = 1 };
            await service.CreateAsync(tour);

            Assert.True(await service.ExistsAsync(tour.Id));

            tour.Title = "New Title";
            await service.UpdateAsync(tour);

            var fetched = await service.GetByIdAsync(tour.Id);
            Assert.NotNull(fetched);
            Assert.Equal("New Title", fetched!.Title);

            await service.DeleteAsync(tour.Id);
            Assert.False(await service.ExistsAsync(tour.Id));
        }
    }
}