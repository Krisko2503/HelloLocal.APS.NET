using HelloLocal.Web.Data;
using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.EntityFrameworkCore;


namespace HelloLocal.Tests
{
    public class LocalGuideServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateGetExistsUpdateAndDeleteAsync_WorksCorrectly()
        {
            using var context = CreateContext();
            var service = new LocalGuideService(context);

            var guide = new LocalGuide
            {
                Name = "Ivan Ivanov",
                City = "Pleven",
                Bio = "Local history enthusiast",
                HourlyRate = 25m
            };

            await service.CreateAsync(guide);

            Assert.True(await service.ExistsAsync(guide.Id));
            Assert.Single(await service.GetAllAsync());

            guide.City = "Sofia";
            await service.UpdateAsync(guide);

            var updated = await service.GetByIdAsync(guide.Id);
            Assert.NotNull(updated);
            Assert.Equal("Sofia", updated!.City);

            await service.DeleteAsync(guide.Id);
            Assert.False(await service.ExistsAsync(guide.Id));
        }
    }
}