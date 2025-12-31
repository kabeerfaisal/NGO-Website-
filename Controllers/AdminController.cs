using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GiveAID.Data;
using GiveAID.Models;

namespace GiveAID.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalDonations = await _context.Donations.CountAsync();
            ViewBag.TotalAmount = await _context.Donations.SumAsync(d => (decimal?)d.Amount) ?? 0;
            ViewBag.TotalCauses = await _context.DonationCauses.CountAsync();
            ViewBag.TotalNGOs = await _context.NGOs.CountAsync();
            ViewBag.TotalPrograms = await _context.EventPrograms.CountAsync();

            ViewBag.RecentDonations = await _context.Donations
                .Include(d => d.User)
                .Include(d => d.Cause)
                .OrderByDescending(d => d.DonationDate)
                .Take(10)
                .ToListAsync();

            return View();
        }

        // GET: Admin/ManageCauses
        public async Task<IActionResult> ManageCauses()
        {
            var causes = await _context.DonationCauses.ToListAsync();
            return View(causes);
        }

        // GET: Admin/CreateCause
        public IActionResult CreateCause()
        {
            return View(new DonationCause());
        }

        // POST: Admin/CreateCause
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCause(DonationCause cause)
        {
            if (ModelState.IsValid)
            {
                _context.DonationCauses.Add(cause);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cause created successfully!";
                return RedirectToAction(nameof(ManageCauses));
            }
            return View(cause);
        }

        // GET: Admin/EditCause/5
        public async Task<IActionResult> EditCause(int? id)
        {
            if (id == null) return NotFound();
            var cause = await _context.DonationCauses.FindAsync(id);
            if (cause == null) return NotFound();
            return View(cause);
        }

        // POST: Admin/EditCause/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCause(int id, DonationCause cause)
        {
            if (id != cause.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cause);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cause updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.DonationCauses.Any(e => e.Id == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(ManageCauses));
            }
            return View(cause);
        }

        // POST: Admin/DeleteCause/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCause(int id)
        {
            var cause = await _context.DonationCauses.FindAsync(id);
            if (cause != null)
            {
                _context.DonationCauses.Remove(cause);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cause deleted successfully!";
            }
            return RedirectToAction(nameof(ManageCauses));
        }

        // GET: Admin/ManageNGOs
        public async Task<IActionResult> ManageNGOs()
        {
            var ngos = await _context.NGOs.ToListAsync();
            return View(ngos);
        }

        // GET: Admin/CreateNGO
        public IActionResult CreateNGO()
        {
            return View(new NGO());
        }

        // POST: Admin/CreateNGO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNGO(NGO ngo)
        {
            if (ModelState.IsValid)
            {
                _context.NGOs.Add(ngo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "NGO added successfully!";
                return RedirectToAction(nameof(ManageNGOs));
            }
            return View(ngo);
        }

        // GET: Admin/ManagePartners
        public async Task<IActionResult> ManagePartners()
        {
            var partners = await _context.Partners.ToListAsync();
            return View(partners);
        }

        // GET: Admin/CreatePartner
        public IActionResult CreatePartner()
        {
            return View(new Partner());
        }

        // POST: Admin/CreatePartner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePartner(Partner partner)
        {
            if (ModelState.IsValid)
            {
                _context.Partners.Add(partner);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Partner added successfully!";
                return RedirectToAction(nameof(ManagePartners));
            }
            return View(partner);
        }

        // GET: Admin/ManageDonations
        public async Task<IActionResult> ManageDonations()
        {
            var donations = await _context.Donations
                .Include(d => d.User)
                .Include(d => d.Cause)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();
            return View(donations);
        }

        // GET: Admin/ManageQueries
        public async Task<IActionResult> ManageQueries()
        {
            var queries = await _context.ContactQueries
                .OrderByDescending(q => q.CreatedDate)
                .ToListAsync();
            return View(queries);
        }

        // POST: Admin/ReplyQuery
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplyQuery(int id, string replyMessage)
        {
            var query = await _context.ContactQueries.FindAsync(id);
            if (query != null)
            {
                query.Replied = true;
                query.ReplyMessage = replyMessage;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Reply sent successfully!";
            }
            return RedirectToAction(nameof(ManageQueries));
        }

        // GET: Admin/RegisteredUsers
        public async Task<IActionResult> RegisteredUsers()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }
    }
}
