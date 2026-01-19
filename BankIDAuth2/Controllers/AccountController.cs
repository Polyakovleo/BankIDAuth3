using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    public IActionResult Login()
    {
        return View();
    }

    public async Task<IActionResult> BankIdLogin()
    {
        await HttpContext.ChallengeAsync(
    new AuthenticationProperties
    {
        RedirectUri = "/Home/Secure"
    });

        return new EmptyResult();
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}
