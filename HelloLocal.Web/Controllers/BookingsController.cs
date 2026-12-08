using HelloLocal.Web.Models;
using HelloLocal.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class BookingsController : Controller
{
    private readonly IBookingService bookingService;
    private readonly ITourExperienceService experienceService;

    public BookingsController(IBookingService bookingService, ITourExperienceService experienceService)
    {
        this.bookingService = bookingService;
        this.experienceService = experienceService;
    }

    // GET: BOOKINGS
    public async Task<IActionResult> Index()
    {
        return View(await bookingService.GetAllAsync());
    }

    // GET: BOOKINGS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await bookingService.GetByIdAsync(id.Value);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // GET: BOOKINGS/Create
    public async Task<IActionResult> Create()
    {
        await PopulateExperiencesAsync();
        return View();
    }

    // POST: BOOKINGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,TouristName,BookingDate,TourExperienceId")] Booking booking)
    {
        ModelState.Remove("Experience");

        if (ModelState.IsValid)
        {
            await bookingService.CreateAsync(booking);
            return RedirectToAction(nameof(Index));
        }

        await PopulateExperiencesAsync(booking.TourExperienceId);
        return View(booking);
    }

    // GET: BOOKINGS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await bookingService.GetByIdAsync(id.Value);
        if (booking == null)
        {
            return NotFound();
        }

        await PopulateExperiencesAsync(booking.TourExperienceId);
        return View(booking);
    }

    // POST: BOOKINGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,TouristName,BookingDate,TourExperienceId")] Booking booking)
    {
        if (id != booking.Id)
        {
            return NotFound();
        }

        ModelState.Remove("Experience");

        if (ModelState.IsValid)
        {
            try
            {
                await bookingService.UpdateAsync(booking);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await bookingService.ExistsAsync(booking.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        await PopulateExperiencesAsync(booking.TourExperienceId);
        return View(booking);
    }

    // GET: BOOKINGS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await bookingService.GetByIdAsync(id.Value);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // POST: BOOKINGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null || !await bookingService.ExistsAsync(id.Value))
        {
            return NotFound();
        }

        await bookingService.DeleteAsync(id.Value);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateExperiencesAsync(int? selectedExperienceId = null)
    {
        var experiences = await experienceService.GetAllAsync(page: 1, pageSize: int.MaxValue);
        ViewBag.Experiences = new SelectList(experiences, "Id", "Title", selectedExperienceId);
    }
}