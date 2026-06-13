using GymSystem.BLL.Services.Classes;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.VeiwModels.PlanViewModels;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MVCSession04.Controllers
{
    public class PlanController : Controller
    {
        // we will make 2 actions (index , Details)

        //private readonly GymDbContext dbContext = new GymDbContext();  // m4 hst5dm context fel controller tany .. bl referance mn al interface repo 

        // referance of interface repo 
        //private readonly IPlanRepository planRepository;
        //public PlanController()
        //{
        //    planRepository = new PlanRepository(); // hna ana lw 3ndy kza version ll plan (for test - for implemnt) .. a2dr a8ir al object bra7ty 7sb al 7ala aly ana feha .. 34an kda ast5dmt refreance interface gwah al class repos bto3ie ast5dm ay object mnhom
        //}

        #region Dependancy Injection 
        private readonly IGenericRepository<Plan> planRepository;
        private readonly IPlanServices planServices;

        public PlanController(IGenericRepository<Plan> _planRepository , IPlanServices planServices)
        {
            planRepository = _planRepository;
            this.planServices = planServices;
        }
        #endregion

        // first action  
        public async Task<IActionResult> Index(CancellationToken token)
        {
            var plan = await planRepository.GetAll(false, token); // token -> hygibo mn al browser .. fa 3mltha fel index() 34an ygily al request mn al browser 

            return View(plan);
        }

        // second Action 
        public async Task<IActionResult> Details(int id, CancellationToken token)
        {
            var plan = await planRepository.GetById(id, token); // token -> hygibo mn al browser .. fa 3mltha fel Details() 34an ygily al request mn al browser 

            if (plan == null)
                RedirectToAction(nameof(Index));

            return View(plan);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var Plan = await planServices.GetPlanToUpdateAsync(id, ct);
            if (Plan is null)
            {
                TempData["ErrorMessage"] = "Plan Can Not Be Edit , Its Not Found";
                return RedirectToAction(nameof(Index));
            }
            
            return View(Plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            // lw tmam ast2bl al ViewModel w a5zno Ka model in database
            var Result = await planServices.UpdatePlanAsync(id, model, ct);

            if (Result.Succsses)
            {
                TempData["SuccessMessage"] = "Session Updated Successfuly";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = Result.Error;
            return View(model);
        }
    }
}
