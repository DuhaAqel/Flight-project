using flightbooking.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace flightbooking.Controllers
{
    public class AirlineController : Controller
    {
        private readonly bookingcontext _context;

        public AirlineController(bookingcontext context)
        {
            _context = context;
        }

        // Check if current user is admin
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        // GET: Airline
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return RedirectToAction("SignIn", "User");

            var airlines = await _context.Airlines.ToListAsync();
            return View(airlines);
        }

        // GET: Airline/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("SignIn", "User");

            var airline = await _context.Airlines.FindAsync(id);
            if (airline == null)
                return NotFound();

            // Get flights for this airline
            var trips = await _context.Trips
                .Where(t => t.AirlineId == id)
                .ToListAsync();

            ViewBag.Trips = trips;
            return View(airline);
        }

        // GET: Airline/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToAction("SignIn", "User");

            return View();
        }

        // POST: Airline/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(airline airline)
        {
            if (!IsAdmin())
                return RedirectToAction("SignIn", "User");

            if (ModelState.IsValid)
            {
                _context.Airlines.Add(airline);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(airline);
        }

        // GET: Airline/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("SignIn", "User");

            var airline = await _context.Airlines.FindAsync(id);
            if (airline == null)
                return NotFound();

            return View(airline);
        }

        // POST: Airline/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(airline airline)
        {
            if (!IsAdmin())
                return RedirectToAction("SignIn", "User");

            if (ModelState.IsValid)
            {
                _context.Airlines.Update(airline);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(airline);
        }

        // POST: Airline/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("SignIn", "User");

            var airline = await _context.Airlines.FindAsync(id);
            if (airline == null)
                return NotFound();

            _context.Airlines.Remove(airline);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
