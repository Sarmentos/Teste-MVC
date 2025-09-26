using Microsoft.AspNetCore.Mvc;

namespace TwTodoList.Controllers;

public class TestController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

}