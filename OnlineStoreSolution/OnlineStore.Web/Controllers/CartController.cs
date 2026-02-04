using Microsoft.AspNetCore.Mvc;
using OnlineStore.Domain;
using System.Net.Http.Json;

namespace OnlineStore.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly HttpClient _httpClient;

        // The constructor gets the HttpClient to talk to your API
        public CartController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        // GET: /Cart/Checkout
        // Shows the checkout page
        [HttpGet]
        public IActionResult Checkout(decimal total)
        {
            ViewBag.Total = total;
            return View(new Order { TotalAmount = total });
        }

        // POST: /Cart/Checkout
        // This is triggered when you click "Place Order"
        [HttpPost]
        public async Task<IActionResult> Checkout(Order order)
        {
            // 1. Check if the user filled out Name, Email, Address, Phone
            if (!ModelState.IsValid)
            {
                ViewBag.Total = order.TotalAmount;
                return View(order);
            }

            // 2. Send the order data to your API OrdersController
            var response = await _httpClient.PostAsJsonAsync("api/orders", order);

            if (response.IsSuccessStatusCode)
            {
                // Success! Go back to Home
                return RedirectToAction("Index", "Home");
            }

            // If API failed, show error
            ModelState.AddModelError("", "Could not process order. Is the API running?");
            ViewBag.Total = order.TotalAmount;
            return View(order);
        }
    }
}