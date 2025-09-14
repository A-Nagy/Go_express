using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Go_express.Models;

namespace Go_express.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly DPROJECTSGO_EXPRESSGO_EXPRESSDBMDFContext _context;

        public ReservationsController(DPROJECTSGO_EXPRESSGO_EXPRESSDBMDFContext context)
        {
            _context = context;
        }

        // GET: Reservations
        public async Task<IActionResult> Index()
        {
            var dPROJECTSGO_EXPRESSGO_EXPRESSDBMDFContext = _context.Reservation.Include(r => r.IdNavigation).Include(r => r.NumberNavigation);
            return View(await dPROJECTSGO_EXPRESSGO_EXPRESSDBMDFContext.ToListAsync());
        }

        // GET: Reservations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservation
                .Include(r => r.IdNavigation)
                .Include(r => r.NumberNavigation)
                .FirstOrDefaultAsync(m => m.Number == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // GET: Reservations/Create
        public IActionResult Create()
        {
            ViewData["Id"] = new SelectList(_context.Members, "Id", "AddressDetails");
            ViewData["Number"] = new SelectList(_context.Trips, "Number", "Describtion");
            return View();
        }

        // POST: Reservations/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StartDate,EndDate,Discount,NetPrice,Number,Id")] Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Id"] = new SelectList(_context.Members, "Id", "AddressDetails", reservation.Id);
            ViewData["Number"] = new SelectList(_context.Trips, "Number", "Describtion", reservation.Number);
            return View(reservation);
        }

        // GET: Reservations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservation.FindAsync(id);
            if (reservation == null)
            {
                return NotFound();
            }
            ViewData["Id"] = new SelectList(_context.Members, "Id", "AddressDetails", reservation.Id);
            ViewData["Number"] = new SelectList(_context.Trips, "Number", "Describtion", reservation.Number);
            return View(reservation);
        }

        // POST: Reservations/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StartDate,EndDate,Discount,NetPrice,Number,Id")] Reservation reservation)
        {
            if (id != reservation.Number)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Number))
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
            ViewData["Id"] = new SelectList(_context.Members, "Id", "AddressDetails", reservation.Id);
            ViewData["Number"] = new SelectList(_context.Trips, "Number", "Describtion", reservation.Number);
            return View(reservation);
        }

        // GET: Reservations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservation = await _context.Reservation
                .Include(r => r.IdNavigation)
                .Include(r => r.NumberNavigation)
                .FirstOrDefaultAsync(m => m.Number == id);
            if (reservation == null)
            {
                return NotFound();
            }

            return View(reservation);
        }

        // POST: Reservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservation.FindAsync(id);
            _context.Reservation.Remove(reservation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservation.Any(e => e.Number == id);
        }
    }
}
