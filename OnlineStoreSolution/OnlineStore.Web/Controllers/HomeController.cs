using Microsoft.AspNetCore.Mvc;
using OnlineStore.Domain;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace OnlineStore.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public HomeController(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            // Ensure there is a trailing slash for the API URL
            var url = configuration.GetValue<string>("ApiBaseUrl") ?? "";
            _apiBaseUrl = url.EndsWith("/") ? url : url + "/";
        }

        /// <summary>
        /// Helper to load the cart count into ViewBag for the header badge
        /// </summary>
        private async Task LoadCartCount()
        {
            int count = 0;
            try
            {
                var response = await _httpClient.GetAsync(_apiBaseUrl + "api/cart");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var items = JsonConvert.DeserializeObject<List<CartItem>>(jsonData);
                    count = items?.Sum(x => x.Quantity) ?? 0;
                }
            }
            catch (Exception) { /* Fail silently to keep the page loading */ }
            ViewBag.CartCount = count;
        }

        // GET: Home/Index
        public async Task<IActionResult> Index()
        {
            await LoadCartCount();
            List<Product> products = new List<Product>();
            try
            {
                var response = await _httpClient.GetAsync(_apiBaseUrl + "api/products");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    products = JsonConvert.DeserializeObject<List<Product>>(jsonData) ?? new List<Product>();
                }
                else
                {
                    TempData["Error"] = "The server returned an error while fetching products.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "The Store API is currently offline. Please try again later.";
            }
            return View(products);
        }

        // GET: Home/Details/5
        public async Task<IActionResult> Details(int id)
        {
            await LoadCartCount();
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
            catch (Exception)
            {
                TempData["Error"] = "Connection to product service failed.";
            }
            return NotFound();
        }

        // POST: Home/AddToCart
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId)
        {
            try
            {
                // 1. Fetch official product details from API to ensure correct Name/Price
                var productResponse = await _httpClient.GetAsync(_apiBaseUrl + "api/products/" + productId);

                if (productResponse.IsSuccessStatusCode)
                {
                    var jsonData = await productResponse.Content.ReadAsStringAsync();
                    var product = JsonConvert.DeserializeObject<Product>(jsonData);

                    if (product != null)
                    {
                        // 2. Prepare the CartItem
                        var cartItem = new CartItem
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Price = product.Price,
                            Quantity = 1
                        };

                        // 3. Post to Cart API
                        var content = new StringContent(JsonConvert.SerializeObject(cartItem), Encoding.UTF8, "application/json");
                        var response = await _httpClient.PostAsync(_apiBaseUrl + "api/cart", content);

                        if (response.IsSuccessStatusCode)
                        {
                            TempData["Success"] = $"{product.Name} added to cart!";
                        }
                        else
                        {
                            TempData["Error"] = "API rejected the cart addition.";
                        }
                    }
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Failed to reach the cart service.";
            }

            // Stays on Index so user can keep shopping
            return RedirectToAction("Index");
        }

        // GET: Home/Cart
        public async Task<IActionResult> Cart()
        {
            await LoadCartCount();
            List<CartItem> cartItems = new List<CartItem>();
            try
            {
                var response = await _httpClient.GetAsync(_apiBaseUrl + "api/cart");
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    cartItems = JsonConvert.DeserializeObject<List<CartItem>>(jsonData) ?? new List<CartItem>();
                }
            }
            catch (Exception)
            {
                TempData["Error"] = "Could not load cart items.";
            }
            return View(cartItems);
        }

        // POST: Home/UpdateQuantity
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int id, int quantity)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(quantity), Encoding.UTF8, "application/json");
                await _httpClient.PutAsync(_apiBaseUrl + "api/cart/" + id, content);
            }
            catch (Exception) { }
            return RedirectToAction("Cart");
        }

        // POST: Home/RemoveFromCart
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            try
            {
                await _httpClient.DeleteAsync(_apiBaseUrl + "api/cart/" + id);
            }
            catch (Exception) { }
            return RedirectToAction("Cart");
        }

        // GET: Home/Checkout
        public async Task<IActionResult> Checkout(decimal total)
        {
            await LoadCartCount();
            ViewBag.Total = total;
            return View(new Order { TotalAmount = total });
        }

        // POST: Home/Checkout
        [HttpPost]
        public async Task<IActionResult> Checkout(Order order)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Total = order.TotalAmount;
                return View(order);
            }

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(order), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(_apiBaseUrl + "api/orders", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Order placed successfully! Check your email for details.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Checkout service is unavailable.");
            }
            ViewBag.Total = order.TotalAmount;
            return View(order);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}