using Microsoft.AspNetCore.Mvc;
using SoftDevLSB03_P01_MVC_Bruna.Models;
using System.Diagnostics;

namespace SoftDevLSB03_P01_MVC_Bruna.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Função que retorna a view MinhaView, que é uma
        // página de exemplo criada para demonstrar o funcionamento do MVC.
        public IActionResult NovaView()
        {
            return View("MinhaView");
        }

        // Função "OlaMundo()" que retorna uma string "Olá, mundo!".
        public string OlaMundo()
        {
            return "Olá, mundo aqui do controlador 'Home'!";
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}