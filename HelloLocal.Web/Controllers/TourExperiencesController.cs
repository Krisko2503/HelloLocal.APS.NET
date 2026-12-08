using System.Security.Claims;
using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class TourExperiencesController : Controller
{
    private const int PageSize = 6;
    private readonly ITourExperienceService experienceService;
    private readonly ILocalGuideService guideService;
    private readonly ICategoryService categoryService;
    private readonly IReviewService reviewService;

    public TourExperiencesController(
        ITourExperienceService experienceService,
        ILocalGuideService guideService,
        ICategoryService categoryService,
        IReviewService reviewService)
    {
        this.experienceService = experienceService;
        this.guideService = guideService;
        this.categoryService = categoryService;
        this.reviewService = reviewService;
    }

    public async Task<IActionResult> Index(string? searchTerm, decimal? maxPrice, int? categoryId, int page = 1)
    {
        page = Math.Max(1, page);
        var totalCount = await experienceService.GetTotalCountAsync(searchTerm, maxPrice, categoryId);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        page = Math.Min(page, totalPages);

        var experiences = await experienceService.GetAllAsync(searchTerm, maxPrice, categoryId, page, PageSize);
        var categories = await categoryService.GetAllAsync();

        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.SearchTerm = searchTerm;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.CategoryId = categoryId;

        return View(experiences);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var experience = await experienceService.GetByIdAsync(id.Value);
        if (experience == null)
        {
            return NotFound();
        }

        experience.Guide = await guideService.GetByIdAsync(experience.LocalGuideId);
        ViewBag.Reviews = await reviewService.GetByExperienceIdAsync(id.Value);
        ViewBag.CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return View(experience);
    }

    // GET: TOUREXPERIENCES/Create
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await PopulateLocalGuidesAsync();
        return View();
    }

    // POST: TOUREXPERIENCES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Id,Title,Description,Price,LocalGuideId,CategoryId")] TourExperience experience)
    {
        ModelState.Remove("Guide");
        ModelState.Remove("Category");
        ModelState.Remove("Reviews");

        if (ModelState.IsValid)
        {
            await experienceService.CreateAsync(experience);
            return RedirectToAction(nameof(Index));
        }

        await PopulateLocalGuidesAsync(experience.LocalGuideId);
        return View(experience);
    }

    // GET: TOUREXPERIENCES/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var experience = await experienceService.GetByIdAsync(id.Value);
        if (experience == null)
        {
            return NotFound();
        }

        await PopulateLocalGuidesAsync(experience.LocalGuideId);
        return View(experience);
    }

    // POST: TOUREXPERIENCES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Price,LocalGuideId,CategoryId")] TourExperience experience)
    {
        if (id != experience.Id)
        {
            return NotFound();
        }

        ModelState.Remove("Guide");
        ModelState.Remove("Category");
        ModelState.Remove("Reviews");

        if (ModelState.IsValid)
        {
            try
            {
                await experienceService.UpdateAsync(experience);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await experienceService.ExistsAsync(experience.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        await PopulateLocalGuidesAsync(experience.LocalGuideId);
        return View(experience);
    }

    // GET: TOUREXPERIENCES/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var experience = await experienceService.GetByIdAsync(id.Value);
        if (experience == null)
        {
            return NotFound();
        }

        return View(experience);
    }

    // POST: TOUREXPERIENCES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null || !await experienceService.ExistsAsync(id.Value))
        {
            return NotFound();
        }

        await experienceService.DeleteAsync(id.Value);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLocalGuidesAsync(int? selectedGuideId = null)
    {
        var guides = await guideService.GetAllAsync();
        ViewBag.LocalGuides = new SelectList(guides, "Id", "Name", selectedGuideId);
    }
}