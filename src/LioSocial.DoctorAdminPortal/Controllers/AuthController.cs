using Microsoft.AspNetCore.Mvc;
namespace LioSocial.DoctorAdminPortal.Controllers;
public sealed class AuthController:Controller
{
    [HttpGet] public IActionResult Login()=>View();
    [HttpPost][ValidateAntiForgeryToken] public IActionResult Login(string email,string password,string role){HttpContext.Session.SetString("PortalRole",role);return role switch{"Admin"=>RedirectToAction("Dashboard","Admin"),"SuperAdmin"=>RedirectToAction("Dashboard","SuperAdmin"),_=>RedirectToAction("Dashboard","Doctor")};}
    [HttpPost][ValidateAntiForgeryToken] public IActionResult Logout(){HttpContext.Session.Clear();return RedirectToAction(nameof(Login));}
}
