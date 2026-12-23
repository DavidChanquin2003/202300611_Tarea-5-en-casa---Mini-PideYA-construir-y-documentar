using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

public class CuentaController : Controller
{
    [HttpGet]
    public IActionResult Ingresar(string? returnUrl = null)
    {
        return View(new IngresarVm { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ingresar(IngresarVm vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var carne = vm.Carne.Trim();
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, carne)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        if (!string.IsNullOrWhiteSpace(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
        {
            return LocalRedirect(vm.ReturnUrl);
        }

        return RedirectToAction("MisPedidos", "Pedidos");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Menu");
    }
}
