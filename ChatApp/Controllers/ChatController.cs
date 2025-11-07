using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Controllers
{
    public class ChatController : Controller
    {
        [Authorize]  // Перевірка, щоб доступ був тільки після авторизації
        public IActionResult Index()
        {
            return View();  // Відображення сторінки чату
        }
    }

}
