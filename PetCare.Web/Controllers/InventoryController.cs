using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class InventoryController : Controller
{
    public IActionResult Dashboard() => View();
    public IActionResult MedicationManagement() => View();
    public IActionResult VaccineManagement() => View();
    public IActionResult StockManagement() => View();
    public IActionResult LowStockExpiryAlerts() => View();
}
