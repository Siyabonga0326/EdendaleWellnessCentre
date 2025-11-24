using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ikhaya_Lempilo.Data;
using Ikhaya_Lempilo.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookingsController(ApplicationDbContext context)
    {
        _context = context;
    }
     
    public async Task<IActionResult> Index()
    {
        var currentUserEmail = User.Identity.Name;
        var userBookings = await _context.Bookings
            .Where(b => b.Email == currentUserEmail)
            .ToListAsync();
        return View(userBookings);
    }

    // GET: Bookings/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(m => m.Id == id);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    
    public IActionResult Create() => View();
 
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FirstName,PhoneNumber,Reason,Message,StartTime,DateOfBirth,Email")] Booking booking)
    {
        DateTime selectedDate = booking.DateOfBirth;
        TimeSpan selectedTime = booking.StartTime;
      

        if (selectedDate < DateTime.Today || selectedDate.DayOfWeek == DayOfWeek.Sunday)
        {
            ModelState.AddModelError("", "Selected date is not available.");
        }

        if ((selectedDate.DayOfWeek >= DayOfWeek.Monday && selectedDate.DayOfWeek <= DayOfWeek.Friday &&
            (selectedTime < TimeSpan.FromHours(8) || selectedTime > TimeSpan.FromHours(16))) ||
            (selectedDate.DayOfWeek == DayOfWeek.Saturday &&
            (selectedTime < TimeSpan.FromHours(8) || selectedTime > TimeSpan.FromHours(12))))
        {
            ModelState.AddModelError("", "Selected time is not within available hours.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["Errors"] = ModelState.Values
                                        .SelectMany(v => v.Errors)
                                        .Select(e => e.ErrorMessage)
                                        .ToList();
            return View(booking);
        }

        //booking.Email = User.Identity.Name;
        //_context.Add(booking);
        //await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    // GET: Bookings/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }
        return View(booking);
    }

    // POST: Booking/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,PhoneNumber,StartTime,DateOfBirth,Reason,Email,Message")] Booking booking)
    {
        if (id != booking.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                booking.Email = User.Identity.Name;
                _context.Update(booking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(booking.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(booking);
    }

 

    // GET: Bookings/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(m => m.Id == id);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // POST: Bookings/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null)
        {
            _context.Bookings.Remove(booking);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookingExists(int id)
    {
        return _context.Bookings.Any(e => e.Id == id);
    }
}
