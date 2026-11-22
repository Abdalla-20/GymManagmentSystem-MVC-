using GymManagmentSystem.BLL.Services.Sessions.Interfaces;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.PL.Controllers;

public class SessionsController : Controller
{
    private readonly ISessionService _sessionService;

    public SessionsController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _sessionService.GetAllSessionsAsync();
        return View(result.Value);
    }

    public async Task<IActionResult> Create()
    {
        await LoadTrainersAndCategoriesForDropDownList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSessionViewModel model)
    {
        var result = await _sessionService.CreateSessionAsync(model);


        if (result.Success)
        {
           TempData["SuccessMessage"] = "Session created successfully.";
           return RedirectToAction(nameof(Index));
        }
        await LoadTrainersAndCategoriesForDropDownList();
        TempData["ErrorMessage"] = result.error;

        return View(model);
    }
    public async Task<IActionResult> Edit(int? id)
    {
        var result = await _sessionService.GetSessionToUpdateAsync(id);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        }

        await LoadTrainersAndCategoriesForDropDownList();

        return View(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(SessionToUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadTrainersAndCategoriesForDropDownList();
            return View(model);
        }
        var result = await _sessionService.UpdateSessionAsync(model);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Session updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = result.error;
            await LoadTrainersAndCategoriesForDropDownList();
            return View(model);
        }


    }

    [HttpGet]
    public async Task<IActionResult> Details(int? Id)
    {
        var result = await _sessionService.GetSessionDetailsAsync(Id);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        }
        return View(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult>Delete (int? id)
    {
        return View(id); 
    }
    
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _sessionService.DeleteSessionAsync(id);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Session deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = result.error;
            return RedirectToAction(nameof(Index));
        }
    }
    
    #region Helper Methods 

    private async Task LoadTrainersAndCategoriesForDropDownList()
    {
        var trainers = await _sessionService.GetTrainersForDropDownAsync();
        var categories = await _sessionService.GetCategoriesForDropDownAsync();
        ViewBag.Trainers = new SelectList(trainers.Value, "Id", "Name");
        ViewBag.Categories = new SelectList(categories.Value, "Id", "CategoryName");
    }

    #endregion

}
