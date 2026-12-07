using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace HelloLocal.Tests
{
    public class CategoryServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateAndGetAllAsync_ReturnsOrderedCategories()
        {
            using var context = CreateContext();
            var service = new CategoryService(context);

            await service.CreateAsync(new Category { Name = "Nightlife" });
            await service.CreateAsync(new Category { Name = "Food & Drinks" });

            var result = (await service.GetAllAsync()).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("Food & Drinks", result[0].Name);
            Assert.Equal("Nightlife", result[1].Name);
        }

        [Fact]
        public async Task GetByIdUpdateAndDeleteAsync_WorksCorrectly()
        {
            using var context = CreateContext();
            var service = new CategoryService(context);

            var category = new Category { Name = "History" };
            await service.CreateAsync(category);

            var fetched = await service.GetByIdAsync(category.Id);
            Assert.NotNull(fetched);
            Assert.Equal("History", fetched!.Name);

            fetched.Name = "History & Culture";
            await service.UpdateAsync(fetched);

            var updated = await service.GetByIdAsync(category.Id);
            Assert.Equal("History & Culture", updated!.Name);

            await service.DeleteAsync(category.Id);
            var deleted = await service.GetByIdAsync(category.Id);
            Assert.Null(deleted);
        }
    }
}