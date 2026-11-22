using GymManagmentSystem.BLL.Services.MemberShip.Classes;
using GymManagmentSystem.BLL.Services.MemberShip.Interfaces;
using GymManagmentSystem.BLL.Services.MemberShip.ViewModels;
using GymManagmentSystem.MVC.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.PL.Controllers;

public class MemberShipController : Controller
{
    private readonly IMemberShipServices _memberShipServices;

    public MemberShipController(IMemberShipServices memberShipServices)
    {
       _memberShipServices = memberShipServices;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await _memberShipServices.GetAllMembershipsAsync(cancellationToken));
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        await PopulateDropdownAsync(cancellationToken);
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownAsync(cancellationToken);
            return View(model);
        }
        var result = await _memberShipServices.CreateMemberShipAsync(model, cancellationToken);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Membership created successfully.";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = result.error;
            await PopulateDropdownAsync(cancellationToken);
            return View(model);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id,CancellationToken ct)
    {
        var result = await _memberShipServices.DeleteActiveMemberShipAsync(id, ct);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Membership canceled successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = result.error;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownAsync(CancellationToken ct )
    {
        ViewBag.Plans = new SelectList(await _memberShipServices.GetAllPlansForSelectListAsync(ct), "Id", "Name");
        ViewBag.Members = new SelectList(await _memberShipServices.GetAllMembersForSelectListAsync(ct), "Id", "Name");
    }
    
}
