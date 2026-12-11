using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class OwnerController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult MyPets() => View();
    public IActionResult PetDetails(int? id) => View();
    public IActionResult BookAppointment() => View();
    public IActionResult MyAppointments() => View();
    public IActionResult MedicalHistory(int? id) => View();
    public IActionResult VaccinationRecords(int? id) => View();
    public IActionResult MyReports() => View();
    public IActionResult MyProfile() => View();
}
