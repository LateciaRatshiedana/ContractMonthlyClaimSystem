using System.Linq;
using System.Reflection.Metadata;
using ContractMonthlyClaimSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class ClaimController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const double hourlyRate = 250; // Adjust as needed

        public ClaimController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Claim/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Claim/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Claim claim, IFormFile Document)

        {
            if (ModelState.IsValid)
            {
                
                claim.TotalAmount = claim.TotalHours * hourlyRate;


                // Add claim
                _context.Claims.Add(claim);
                _context.SaveChanges();

                // Add ClaimLines
                if (claim.ClaimLines != null)
                {
                    foreach (var line in claim.ClaimLines)
                    {
                        line.ClaimID = claim.ClaimID;
                        _context.ClaimLines.Add(line);
                    }
                    _context.SaveChanges();
                }

                // Handle supporting document
                if (Document != null && Document.Length > 0)
                {
                    var fileName = Path.GetFileName(Document.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Document.CopyTo(stream);
                    }

                    var supportingDoc = new SupportingDocument
                    {
                        ClaimID = claim.ClaimID,
                        FilePath = "/uploads/" + fileName,
                        UploadDate = DateTime.Now
                    };

                    _context.SupportingDocuments.Add(supportingDoc);
                    _context.SaveChanges();
                }

                return RedirectToAction("Index");
            }

            return View(claim);
        }

        // GET: Claim/Index
        public IActionResult Index()
        {
            var claims = _context.Claims
                                 .Include(c => c.ClaimLines)
                                 .Include(c => c.SupportingDocuments)
                                 .ToList();

            return View(claims);
        }

        // GET: Claim/Approve
        public IActionResult Approve()
        {
            var pendingClaims = _context.Claims
                                        .Where(c => c.Status == "Pending")
                                        .ToList();
            return View(pendingClaims);
        }

        // POST: Claim/SetStatus
        [HttpPost]
        public IActionResult SetStatus(int claimId, string status)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == claimId);
            if (claim != null)
            {
                claim.Status = status;
                _context.SaveChanges();
            }
            return RedirectToAction("Approve");
        }
    }
}


