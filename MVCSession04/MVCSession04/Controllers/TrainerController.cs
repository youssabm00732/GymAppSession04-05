using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Classes;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.VeiwModels.TrainerViewModels;
using GymSystem.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVCSession04.Controllers
{
    public class TrainerController : Controller
    {
        #region Dependancy Injection 
        private readonly ITrainerServices trainerServices;
        public TrainerController(ITrainerServices trainerServices)
        {
            this.trainerServices = trainerServices;
        }
        #endregion

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Trainers = await trainerServices.GetAllTrainers(ct);
            return View(Trainers);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(nameof(Create), model);


            var Result = await trainerServices.CreatTrainers(model, ct);

            if (Result)
                TempData["Success"] = "Member Created Sucessfully";
            else
                TempData["Failed"] = "Faild to Create member";

            return RedirectToAction(nameof(Index));




        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var Trainer = await trainerServices.GetTrainerByIdAsync(id, ct);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(Trainer);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            // call service to get al viewmodel aly h3rdo fel View 
            var Trainer = await trainerServices.GetTrainerToUpdateAsync(id, ct);

            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Can Not Be Edit , Its Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(Trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var Trainer = await trainerServices.UpdateTrainerAsync(id, model, ct);

            if (Trainer.Succsses)
            {
                TempData["SuccessMessage"] = "Session Updated Successfuly";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = Trainer.Error;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            // service -> to get ViewModle 
            var trainer = await trainerServices.GetTrainerById(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var trainer = await trainerServices.RemoveTrainerAsync(id, ct);

            TempData[trainer.Succsses ? "SuccessMessage" : "ErrorMessage"] =
                trainer.Succsses ? "Trainer Deleted Successfully" : trainer.Error;

            return RedirectToAction(nameof(Index));
        }

    }
}
