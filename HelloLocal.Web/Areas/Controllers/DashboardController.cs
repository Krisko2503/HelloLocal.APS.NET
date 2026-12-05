using HelloLocal.Web.Services;
using Helusing.HelloLocal.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace HelloLocal.Web.Areas.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ILocalGuideService guideService;
        private readonly ITourExperienceService experienceService;
        private readonly IBookingService bookingService;
        private readonly ICategoryService categoryService;

        public DashboardController(
            ILocalGuideService guideService,
            ITourExperienceService experienceService,
            IBookingService bookingService,
            ICategoryService categoryService)
        {
            this.guideService = guideService;
            this.experienceService = experienceService;
            this.bookingService = bookingService;
            this.categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.GuidesCount = (await guideService.GetAllAsync()).Count();
            ViewBag.ExperiencesCount = await experienceService.GetTotalCountAsync();
            ViewBag.BookingsCount = (await bookingService.GetAllAsync()).Count();
            ViewBag.CategoriesCount = (await categoryService.GetAllAsync()).Count();

            return View();
        }
    }
}