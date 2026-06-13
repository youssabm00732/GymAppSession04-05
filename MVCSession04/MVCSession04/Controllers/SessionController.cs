using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.VeiwModels.SessionViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualBasic;

namespace MVCSession04.Controllers
{
    public class SessionController : Controller
    {

        #region Dependancy Injection
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        } 
        #endregion
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Sessions = await sessionService.GetAllSessionAsync(ct);
            return View(Sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateDrobDownAsync(ct);
            return View();
        }
        // Private Function for CategorySelectViewModel and TrainerSelectViewModel
        private async Task PopulateDrobDownAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Categories = new SelectList(await sessionService.GetCategoryForDropDownAsync(ct), "Id", "CategoryName");
        }

        #region What Mean Of SelectList 
        /*
          fel Front-end bta3 al DropDown Menu .. ana bb3tlo al Items GetTrainersForDropDownAsync (feha asma2 al trainers bel Id) nfs al klam fel Cartegory
           bs al DropDown menu bganb al Items hya 3ayza 7agten mohmen "key" "value"
           w dol lazm yb2o gwa al Items .. fa f3ln al TrainerSelectViewModel (id , name) 
           CategorySelectViewModel (id , CategoryName) .. fa bb3thom m3 al SelectList 
           34an al DropDown T4t8l -> w ttl3le al Values aly 3ndy fel Items (names)
         */
        #endregion

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model , CancellationToken ct)
        {
            
            // lw al Inputs kolha Fadya 
            // tb m3na an al Inputs kolha fadya = Selectat brdo Fadya fa hmlaha tany
            if (!ModelState.IsValid) 
            {
                
                await PopulateDrobDownAsync(ct); // 34an amla al Selectat tany bel Items lma ysgl tany fel form yla2i lists 5tar mnha fel trainer + category
                return View(model);
            }
            var Result = await sessionService.CreateSessionAsync(model, ct);
            
            if (Result.Succsses) 
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index)); // y3ne al Session Created tmam w htzhr fel Session/Index
            }
            await PopulateDrobDownAsync(ct);
            TempData["FaildMessage"] = Result.Error;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var Session = await sessionService.GetSessionByIdAsync(id, ct);
            if (Session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(Session);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var Session = await sessionService.GetSessionToUpdateAsync(id, ct);

            if (Session is null)
            {
                TempData["ErrorMessage"] = "Session Can Not Be Edit , Its Not Found";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDrobDownAsync(ct);
            return View(Session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDrobDownAsync(ct);
                return View(model);
            }
            // lw tmam ast2bl al ViewModel w a5zno Ka model in database
            var Result = await sessionService.UpdateSessionAsync(id, model, ct);

            if (Result.Succsses)
            {
                TempData["SuccessMessage"] = "Session Updated Successfuly";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = Result.Error;

            await PopulateDrobDownAsync(ct);
            return View(model);

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            // hnade 3la al Session bel Id bta3ha -> b3d kda ams7ha 
            var Session = await sessionService.GetSessionById(id,ct); // kda gbt al session 

            // Validations 
            if (Session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(Session);
           
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await sessionService.RemoveSessionAsync(id, ct); // hyms7 al Session bel Id bta3ha gwa fel DataBase

            TempData[result.Succsses ? "SuccessMessage" : "ErrorMessage"] = result.Succsses ? "Session Deleted Successfuly" : result.Error;
            return RedirectToAction(nameof(Index));
        }
    }
}
