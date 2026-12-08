using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class LocalGuidesController : Controller
{
    private readonly ILocalGuideService guideService;

    public LocalGuidesController(ILocalGuideService guideService)
    {
        this.guideService = guideService;
    }

    // GET: LOCALGUIDES
    public async Task<IActionResult> Index()    
    {
        return View(await guideService.GetAllAsync());
    }

    // GET: LOCALGUIDES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var localGuide = await guideService.GetByIdAsync(id.Value);
        if (localGuide == null)
        {
            return NotFound();
        }

        return View(localGuide);
    }

    // GET: LOCALGUIDES/Create
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: LOCALGUIDES/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Id,Name,City,Bio,HourlyRate")] LocalGuide localGuide)
    {
        ModelState.Remove("Experiences"); 

        if (ModelState.IsValid)
        {
            await guideService.CreateAsync(localGuide);
            return RedirectToAction(nameof(Index));
        }
        return View(localGuide);
    }
    // GET: LOCALGUIDES/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var localGuide = await guideService.GetByIdAsync(id.Value);
        if (localGuide == null)
        {
            return NotFound();
        }

        return View(localGuide);
    }

    // POST: LOCALGUIDES/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,City,Bio,HourlyRate")] LocalGuide localGuide)
    {
        if (id != localGuide.Id)
        {
            return NotFound();
        }

      
        ModelState.Remove("Experiences");

        if (ModelState.IsValid)
        {
            try
            {
                await guideService.UpdateAsync(localGuide);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await guideService.ExistsAsync(localGuide.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(localGuide);
    }

    // GET: LOCALGUIDES/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var localGuide = await guideService.GetByIdAsync(id.Value);
        if (localGuide == null)
        {
            return NotFound();
        }

        return View(localGuide);
    }

    // POST: LOCALGUIDES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null || !await guideService.ExistsAsync(id.Value))
        {
            return NotFound();
        }

        await guideService.DeleteAsync(id.Value);
        return RedirectToAction(nameof(Index));
    }
}
