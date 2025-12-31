using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GiveAID.Data;
using GiveAID.Models;
using System.Security.Claims;

namespace GiveAID.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Donation
        public async Task<IActionResult> Index()
        {
            var causes = await _context.DonationCauses.ToListAsync();
            return View(causes);
        }

        // GET: Donation/Donate/5
        [Authorize]
        public async Task<IActionResult> Donate(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cause = await _context.DonationCauses.FindAsync(id);
            if (cause == null)
            {
                return NotFound();
            }

            ViewBag.Cause = cause;
            return View();
        }

        // POST: Donation/Donate
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> ProcessDonation(int causeId, decimal amount, string cardNumber, 
            string expiryDate, string cvv, string nameOnCard)
        {
            // Validate inputs
            if (amount <= 0)
            {
                ModelState.AddModelError("", "Amount must be greater than zero");
                var cause = await _context.DonationCauses.FindAsync(causeId);
                ViewBag.Cause = cause;
                return View("Donate");
            }

            // Dummy payment validation
            if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length != 16)
            {
                ModelState.AddModelError("", "Invalid card number");
                var cause = await _context.DonationCauses.FindAsync(causeId);
                ViewBag.Cause = cause;
                return View("Donate");
            }

            // Create donation record
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var donation = new Donation
            {
                UserId = userId,
                CauseId = causeId,
                Amount = amount,
                DonationDate = DateTime.Now,
                TransactionId = $"TXN{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}",
                Status = "Success"
            };

            _context.Donations.Add(donation);

            // Update raised amount for the cause
            var selectedCause = await _context.DonationCauses.FindAsync(causeId);
            if (selectedCause != null)
            {
                selectedCause.RaisedAmount += amount;
            }

            await _context.SaveChangesAsync();

            TempData["TransactionId"] = donation.TransactionId;
            TempData["Amount"] = amount.ToString("F2");
            TempData["CauseName"] = selectedCause?.Title;

            return RedirectToAction(nameof(Success));
        }

        // GET: Donation/Success
        [Authorize]
        public IActionResult Success()
        {
            ViewBag.TransactionId = TempData["TransactionId"];
            ViewBag.Amount = TempData["Amount"];
            ViewBag.CauseName = TempData["CauseName"];
            return View();
        }

        // GET: Donation/History
        [Authorize]
        public async Task<IActionResult> History()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var donations = await _context.Donations
                .Include(d => d.Cause)
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            return View(donations);
        }
    }
}
