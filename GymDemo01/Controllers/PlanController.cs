using GymDemo01.Contexts;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Classes;
using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Runtime.InteropServices;

namespace GymSystemDemo.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanController(IPlanRepository PlanRepo , IMembershipRepository membershipRepo)
        {
            planRepo = PlanRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index() // The Task Make A Mark That It's Async
        {
            var plans = await planRepo.GetAllAsync(); // -> Goes To IPlanRepository
            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.InActive
            });
            return View(planVM); // View(Model)
        }

        #region Edit Action
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default) 
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan == null || !plan.InActive)
            {
                // Error Message -> Session05
                return RedirectToAction(nameof(Index));
            }

            // You Cannot Update Plan Already Has Active Memberships
            // Has Memeberships Or NOT ?
            var HasMemberships = await membershipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct); // The Expression Delegate
            if (HasMemberships)
            {
                // Error Message -> Session05
                return RedirectToAction(nameof(Index));
            }

            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays

            };

            return View(PlanVM);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id , EditPlanViewModel plan, CancellationToken ct)
        {
            // Get The Plan From Source [Database]
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB == null || !planDB.InActive)
            {
                // Error Message -> Session05
                return RedirectToAction(nameof(Index));
            }
            var HasMemberships = await membershipRepo
              .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct); // The Expression Delegate
            if (HasMemberships)
            {
                // Error Message -> Session05
                return RedirectToAction(nameof(Index));
            }

            // Ready To Update
            // Updated Local [App]
            // Manual Mapping :
            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            // Update on Database -> SaveChanges() -> DbContext -> Repo
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                // Succes Message 
                return RedirectToAction(nameof(Index));
            }

            // Model Error 
            ModelState.AddModelError(string.Empty, "Failed To Update The Plan , Try Again later...");
            return View(plan); 
        }
        #endregion

    }
}
// Repository Pattern :
// Depends On Abstraction (IPlan Repository) , Not Implementation.
// Plan Controller -> IPlan Repository -> Plan Repository.