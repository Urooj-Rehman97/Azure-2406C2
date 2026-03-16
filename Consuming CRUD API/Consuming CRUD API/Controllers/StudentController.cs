using Consuming_CRUD_API.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace Consuming_CRUD_API.Controllers
{
    public class StudentController : Controller
    {
        HttpClient client = new HttpClient();
        public string url = "https://localhost:7222/api/Student";
        public IActionResult Index()
        {
            List<Student> std = new List<Student>();
            HttpResponseMessage response = client.GetAsync(url).Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<List<Student>>(result);
                if(data != null)
                {
                    return View(data);
                }
                return View();
            }
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

         [HttpPost]
        public IActionResult Create(Student std)
        {
            string data = JsonConvert.SerializeObject(std);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = client.PostAsync(url, content).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["success"] = "Submit Successfully";
                return RedirectToAction("Index");
            }
            return View();
        }

        //Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Student s = new Student();
            HttpResponseMessage response = client.GetAsync($"{url}/{id}").Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);

                if(data != null)
                {
                    s = data;
                    return View(s);
                }
            }
            return View();
        }

        [HttpPost]
        public IActionResult Edit(int id, Student std)
        {
            string data = JsonConvert.SerializeObject(std);
            StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
            HttpResponseMessage response = client.PutAsync($"{url}/{id}", content).Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["update"] = "Record Updated Successfully";
                return RedirectToAction("Index");
            }
            return View();

        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            Student s = new Student();
            HttpResponseMessage response = client.GetAsync($"{url}/{id}").Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);

                if (data != null)
                {
                    s = data;
                    return View(s);
                }
            }
            return View();
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            Student s = new Student();
            HttpResponseMessage response = client.GetAsync($"{url}/{id}").Result;
            if (response.IsSuccessStatusCode)
            {
                string result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<Student>(result);

                if (data != null)
                {
                    s = data;
                    return View(s);
                }
            }
            return View();
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int id)
        {
            HttpResponseMessage response = client.DeleteAsync($"{url}/{id}").Result;
            if (response.IsSuccessStatusCode)
            {
                TempData["delete"] = "Record Delete Successfully";
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
