using System.Diagnostics;
using System.Net;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Models;

namespace MovieAPI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(string movieName)
        {
            try
            {
                if (string.IsNullOrEmpty(movieName))
                {
                    return View();
                }
                else
                {

                    WebClient web = new WebClient();
                    //WebCLient ek builtin class hy jo http request s data bhejny ka km krti h
                    //web iska 1 obj jo hmarz pas data loekr ayega

                    var url = web.DownloadString($"http://www.omdbapi.com/?t={movieName}&apikey=deec4fd0");
                    //download string 1 method h jo http ki get request bhejta h or jo response ata h ussy string m convert krta h

                    JsonNode data = JsonNode.Parse(url);
                    //jsonNode jo b string ki format m data ata h ussy json Node m convert krta h, JsonNode standard format h json object ka
                    if (data["Response"] != null && data["Response"].ToString().ToLower() == "true")
                    {
                        ViewBag.Poster = data["Poster"];
                        ViewBag.Title = data["Title"];
                        ViewBag.Year = data["Year"];
                        ViewBag.Desc = data["Plot"];
                    }
                    else
                    {
                        ViewBag.Error = "Movie cannot be found";
                    }


                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Fetching Movie: " + ex.Message;
            }
                return View();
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
