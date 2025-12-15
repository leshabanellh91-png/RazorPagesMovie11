using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovie1.Data;
using RazorPagesMovie1.Models; // Make sure Booking and Movie are in this namespace
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace RazorPagesMovie1.Pages.Bookings
{
    [Authorize] // Only logged-in users can access
    public class HistoryModel : PageModel
    {
        private readonly RazorPagesMovie1Context _context;

        public HistoryModel(RazorPagesMovie1Context context)
        {
            _context = context;
        }

        // List of bookings for the logged-in user
        public IList<RazorMovieProject.Models.Booking> UserBookings { get; set; } = new List<RazorMovieProject.Models.Booking>();

        // Filter from query string (All, Active, Completed, Cancelled)
        [BindProperty(SupportsGet = true)]
        public string Filter { get; set; } = "All";

        public async Task OnGetAsync()
        {
            // Get logged-in user ID
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                UserBookings = new List<RazorMovieProject.Models.Booking>();
                return;
            }

            // Base query
            var query = _context.Bookings
                        .Where(b => b.UserId == userId)
                        .Include(b => b.Movie);

            // Apply filter only if not "All"
            if (!string.IsNullOrEmpty(Filter) && Filter.ToLower() != "all")
            {
                var filterLower = Filter.ToLower();
                query = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<RazorMovieProject.Models.Booking, Movie?>)query.Where(b => b.Status != null && b.Status.ToLower() == filterLower);
            }

            UserBookings = await query
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }
}
