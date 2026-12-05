using System.Security.Claims;
using System.Threading.Tasks;
using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelloLocal.Web.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly IReviewService reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            this.reviewService = reviewService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int tourExperienceId, int rating, string comment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment) || comment.Length < 5)
            {
                TempData["ReviewError"] = "Please provide a rating between 1 and 5 and a comment of at least 5 characters.";
                return RedirectToAction("Details", "TourExperiences", new { id = tourExperienceId });
            }

            var review = new Review
            {
                TourExperienceId = tourExperienceId,
                Rating = rating,
                Comment = comment,
                UserId = userId
            };

            await reviewService.CreateAsync(review);

            return RedirectToAction("Details", "TourExperiences", new { id = tourExperienceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int tourExperienceId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            bool isAdmin = User.IsInRole("Admin");
            await reviewService.DeleteAsync(id, userId, isAdmin);

            return RedirectToAction("Details", "TourExperiences", new { id = tourExperienceId });
        }
    }
}