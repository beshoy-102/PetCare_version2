using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class VeterinarianController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult MyAppointments() => View();
    public IActionResult PetMedicalProfile(int? id) => View();
    public IActionResult MedicalRecordManagement() => View();
    public IActionResult TreatmentsPrescriptions() => View();
    public IActionResult VaccinationManagement() => View();
    public IActionResult MedicineAvailability() => View();
    public IActionResult MySchedule() => View();
}
