using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();  // Ця сторінка буде доступна тільки авторизованим користувачам
    }
}


