using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class AdminController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult UserManagement() => View();
    public IActionResult StaffManagement() => View();
    public IActionResult StaffSpecializations() => View();
    public IActionResult StaffScheduleManagement() => View();
    public IActionResult ClinicServicesWorkingHours() => View();
    public IActionResult AppointmentOversight() => View();
    public IActionResult InventoryOversight() => View();
    public IActionResult ResearchPublicationsManagement() => View();
    public IActionResult LostFoundModeration() => View();
    public IActionResult PetMatchesManagement() => View();
    public IActionResult ReportsStatistics() => View();
}
