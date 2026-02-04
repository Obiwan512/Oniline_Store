using Microsoft.AspNetCore.Mvc;
using OnlineStore.Domain;
using Newtonsoft.Json;
using System.Text;

namespace OnlineStore.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public AdminController(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _apiBaseUrl = configuration.GetValue<string>("ApiBaseUrl") ?? "";
        }

        // 1. List Products for Admin
        public async Task<IActionResult> Index()
        {
            try
            {
                var response = await _httpClient.GetAsync(_apiBaseUrl + "api/products");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var products = JsonConvert.DeserializeObject<List<Product>>(jsonData);
                    return View(products);
                }
                TempData["Error"] = "Could not fetch products from server.";
            }
            catch (Exception)
            {
                TempData["Error"] = "The Store API is currently offline.";
            }
            return View(new List<Product>());
        }

        // 2. View Customer Orders (Additional 5 points)
        public async Task<IActionResult> Orders()
        {
            try
            {
                var response = await _httpClient.GetAsync(_apiBaseUrl + "api/orders");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var orders = JsonConvert.DeserializeObject<List<Order>>(jsonData);
                    return View(orders);
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Connection to Order API failed.";
            }
            return View(new List<Order>());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid) return View(product);

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(product), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_apiBaseUrl + "api/products", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Product created successfully!";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "API Connection error.");
            }
            return View(product);
        }

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync(_apiBaseUrl + "api/products/" + id);
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var product = JsonConvert.DeserializeObject<Product>(jsonData);
                    return View(product);
                }
            }
            catch (Exception) { }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product)
        {
            if (!ModelState.IsValid) return View(product);

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(product), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync(_apiBaseUrl + "api/products/" + product.Id, content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Product updated successfully!";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "API Connection error.");
            }
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync(_apiBaseUrl + "api/products/" + id);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Product deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "API failed to delete product.";
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "API Connection error during deletion.";
            }
            return RedirectToAction("Index");
        }
    }
}