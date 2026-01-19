using flightbooking.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace flightbooking.Controllers
{
    public class TripController : Controller
    {
        private readonly bookingcontext _context;

        public TripController(bookingcontext context)
        {
            _context = context;
        }

        // GET: Trip
        public async Task<IActionResult> Index(string? fromCity, string? toCity)
        {
            var trips = _context.Trips.Include(t => t.Airline).AsQueryable();

            if (!string.IsNullOrEmpty(fromCity))
                trips = trips.Where(t => t.FromCity.Contains(fromCity));

            if (!string.IsNullOrEmpty(toCity))
                trips = trips.Where(t => t.ToCity.Contains(toCity));

            return View(await trips.ToListAsync());
        }

        // GET: Trip/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Airline)
                .FirstOrDefaultAsync(t => t.TripId == id);

            if (trip == null)
                return NotFound();

            return View(trip);
        }

        // GET: Trip/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
                return RedirectToAction("SignIn", "User");

            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "AirlineId", "Name");
            return View();
        }

        // POST: Trip/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(trip trip)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
                return RedirectToAction("SignIn", "User");

            if (ModelState.IsValid)
            {
                _context.Trips.Add(trip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "AirlineId", "Name", trip.AirlineId);
            return View(trip);
        }

        // GET: Trip/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
                return RedirectToAction("SignIn", "User");

            var trip = await _context.Trips.FindAsync(id);
            if (trip == null)
                return NotFound();

            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "AirlineId", "Name", trip.AirlineId);
            return View(trip);
        }

        // POST: Trip/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(trip trip)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
                return RedirectToAction("SignIn", "User");

            if (ModelState.IsValid)
            {
                _context.Trips.Update(trip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "AirlineId", "Name", trip.AirlineId);
            return View(trip);
        }

        // POST: Trip/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            // Check if user is admin
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole != "Admin")
                return RedirectToAction("SignIn", "User");

            var trip = await _context.Trips.FindAsync(id);
            if (trip == null)
                return NotFound();

            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}