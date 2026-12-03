using System;
using System.Linq;
using HelloLocal.Web.Models;

namespace HelloLocal.Web.Data
{
    public static class DataSeeder
    {
        public static void Seed(ApplicationDbContext dbContext)
        {
            if (!dbContext.Categories.Any())
            {
                var categories = new[]
                {
                    new Category { Name = "History & Culture" },
                    new Category { Name = "Photography" },
                    new Category { Name = "Food & Drinks" },
                    new Category { Name = "Nightlife" },
                    new Category { Name = "Nature & Seaside" }
                };

                dbContext.Categories.AddRange(categories);
                dbContext.SaveChanges();
            }

            if (!dbContext.LocalGuides.Any())
            {
                var guide1 = new LocalGuide
                {
                    Name = "Ivan Ivanov",
                    City = "Pleven",
                    Bio = "Experienced local guide focusing on historical landmarks and urban culture.",
                    HourlyRate = 25m
                };

                var guide2 = new LocalGuide
                {
                    Name = "Maria Marinova",
                    City = "Sofia",
                    Bio = "Professional photographer offering scenic walking tours and visual storytelling.",
                    HourlyRate = 30m
                };

                var guide3 = new LocalGuide
                {
                    Name = "Georgi Georgiev",
                    City = "Varna",
                    Bio = "Specializing in seaside walks, maritime history, and culinary experiences.",
                    HourlyRate = 20m
                };

                dbContext.LocalGuides.AddRange(guide1, guide2, guide3);
                dbContext.SaveChanges();

                var historyCategory = dbContext.Categories.FirstOrDefault(c => c.Name == "History & Culture");
                var photoCategory = dbContext.Categories.FirstOrDefault(c => c.Name == "Photography");
                var seasideCategory = dbContext.Categories.FirstOrDefault(c => c.Name == "Nature & Seaside");

                var tour1 = new TourExperience
                {
                    Title = "Historical Center Tour",
                    Description = "A comprehensive walking tour through the main historical landmarks with scheduled breaks.",
                    Price = 20.00m,
                    LocalGuideId = guide1.Id,
                    CategoryId = historyCategory?.Id
                };

                var tour2 = new TourExperience
                {
                    Title = "Urban Photography Walk",
                    Description = "Discover the best urban architecture spots for photography. Suitable for all skill levels.",
                    Price = 50.00m,
                    LocalGuideId = guide2.Id,
                    CategoryId = photoCategory?.Id
                };

                var tour3 = new TourExperience
                {
                    Title = "Seaside Culture Tour",
                    Description = "Evening walk focusing on local maritime history and traditional seafood.",
                    Price = 35.00m,
                    LocalGuideId = guide3.Id,
                    CategoryId = seasideCategory?.Id
                };

                dbContext.TourExperiences.AddRange(tour1, tour2, tour3);
                dbContext.SaveChanges();

                if (!dbContext.Bookings.Any())
                {
                    var booking1 = new Booking
                    {
                        TouristName = "Kristiyan",
                        BookingDate = new DateTime(2026, 11, 23, 16, 0, 0),
                        TourExperienceId = tour1.Id
                    };

                    dbContext.Bookings.Add(booking1);
                    dbContext.SaveChanges();
                }
            }
        }
    }
}