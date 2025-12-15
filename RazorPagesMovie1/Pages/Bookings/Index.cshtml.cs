using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorMovieProject.Models;
using RazorPagesMovie1.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace RazorPagesMovie1.Pages.Bookings
{
    public class IndexModel : PageModel
    {
        private readonly RazorPagesMovie1Context _context;

        public IndexModel(RazorPagesMovie1Context context)
        {
            _context = context;
        }

        public IList<Booking> Bookings { get; set; } = default!;

        // GET: Load all bookings except cancelled ones
        public async Task OnGetAsync()
        {
            Bookings = await _context.Bookings
                            .Include(b => b.Movie)                    // Include related Movie entity
                            .Where(b => b.Status != "Cancelled")     // Hide cancelled bookings (optional)
                            .ToListAsync();
        }

        // POST: Cancel a booking
        public async Task<IActionResult> OnPostCancelAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null && booking.Status != "Cancelled")
            {
                booking.Status = "Cancelled";
                await _context.SaveChangesAsync();

                TempData["Message"] = "Booking cancelled successfully!";
                TempData["MessageType"] = "success";
            }

            return RedirectToPage();
        }
    }
}
