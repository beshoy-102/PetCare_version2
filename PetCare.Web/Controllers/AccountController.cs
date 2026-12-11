using Microsoft.AspNetCore.Mvc;
namespace PetCare.Web.Controllers;
public class AccountController : Controller
{
    [HttpGet] public IActionResult Login() => View();
    // Pages-only phase: no real authentication. The email just decides which dashboard to open.
    [HttpPost] public IActionResult Login(string email)
    {
        email = (email ?? "").ToLower();
        if (email.StartsWith("vet")) return Redirect("/Veterinarian/Dashboard");
        if (email.StartsWith("reception")) return Redirect("/Receptionist/Dashboard");
        if (email.StartsWith("inventory")) return Redirect("/Inventory/Dashboard");
        if (email.StartsWith("admin")) return Redirect("/Admin/Dashboard");
        return Redirect("/Owner/Dashboard");
    }
    public IActionResult Register() => View();
    public IActionResult Logout() => Redirect("/");
}
