using Microsoft.AspNetCore.Mvc;
using ContractMonthlyClaimSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ContractMonthlyClaimSystem.Controllers
{
    public class ApprovalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApprovalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Show all pending claims
        public IActionResult Index()
        {
            var pendingClaims = _context.Claims
                .Where(c => c.Status == "Pending")
                .Include(c => c.ClaimLines)
                .ToList();

            return View(pendingClaims);
        }

        // ✅ Approve claim
        [HttpPost]
        public IActionResult Approve(int claimId, string approvedBy, string role)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == claimId);
            if (claim != null)
            {
                claim.Status = "Approved";

                _context.Approvals.Add(new Approval
                {
                    ClaimID = claimId,
                    ApprovedBy = approvedBy,
                    Role = role,
                    DateApproved = DateTime.Now
                });

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ✅ Reject claim
        [HttpPost]
        public IActionResult Reject(int claimId, string approvedBy, string role)
        {
            var claim = _context.Claims.FirstOrDefault(c => c.ClaimID == claimId);
            if (claim != null)
            {
                claim.Status = "Rejected";

                _context.Approvals.Add(new Approval
                {
                    ClaimID = claimId,
                    ApprovedBy = approvedBy,
                    Role = role,
                    DateApproved = DateTime.Now
                });

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}

