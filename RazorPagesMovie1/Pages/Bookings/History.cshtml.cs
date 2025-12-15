using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorMovieProject.Models;
using RazorPagesMovie1.Data;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace RazorPagesMovie1.Pages.Bookings
{
    [Authorize] // Only allow logged-in users
    public class HistoryModel : PageModel
    {
        private readonly RazorPagesMovie1Context _context;

        public HistoryModel(RazorPagesMovie1Context context)
        {
            _context = context;
        }

        // List of bookings for the logged-in user
        public IList<Booking> UserBookings { get; set; } = default!;

        // Holds the selected filter from the query string
        [BindProperty(SupportsGet = true)]
        public string Filter { get; set; } = string.Empty;

        // GET: Fetch bookings with optional filtering
        public async Task OnGetAsync()
        {
            // Get logged-in user ID using Claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // If no user ID is found, return an empty list
            if (string.IsNullOrEmpty(userId))
            {
                UserBookings = new List<Booking>();
                return;
            }

            // Start with all bookings for the logged-in user
            var query = _context.Bookings
                .Where(b => b.UserId == userId)
                .Include(b => b.Movie) // include Movie if Booking has a navigation property
                .AsQueryable();

            // Apply filter if provided (case-insensitive)
            if (!string.IsNullOrEmpty(Filter) && Filter != "All")
            {
                query = query.Where(b => b.Status.ToLower() == Filter.ToLower());
            }

            // Execute query and order by BookingDate descending
            UserBookings = await query
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }
}
