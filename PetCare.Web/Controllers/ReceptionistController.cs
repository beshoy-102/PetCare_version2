using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class ReceptionistController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult AppointmentManagement() => View();
    public IActionResult EmergencyRequests() => View();
    public IActionResult OwnersPetsSearch() => View();
    public IActionResult RegisterOwnerPet() => View();
    public IActionResult CheckInAppointmentStatus() => View();
    public IActionResult StaffAvailability() => View();
}
