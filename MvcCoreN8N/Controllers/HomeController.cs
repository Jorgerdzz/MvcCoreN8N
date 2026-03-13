using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MvcCoreN8N.Models;
using MvcCoreN8N.Services;

namespace MvcCoreN8N.Controllers
{
    public class HomeController : Controller
    {

        private N8NService service;

        public HomeController(N8NService service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://www.atleticodemadrid.com/");
            urlList.Add("https://www.marca.com/");
            urlList.Add("https://techriders.tajamar.es/tech-riders/");
            ViewData["URLS"] = urlList;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string web)
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://www.atleticodemadrid.com/");
            urlList.Add("https://www.marca.com/");
            urlList.Add("https://techriders.tajamar.es/tech-riders/");
            ViewData["URLS"] = urlList;
            Response respuesta = await this.service.Execute(web);
            return View(respuesta.Imagenes);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
