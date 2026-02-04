using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Infrastructure.Data;
using OnlineStore.Domain;
using OnlineStore.Infrastructure.Data;

namespace OnlineStore.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class OrdersController : ControllerBase
	{
		private readonly StoreDbContext _context;

		public OrdersController(StoreDbContext context)
		{
			_context = context;
		}

		// This is what the Admin Page calls to see "Customer Orders"
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
		{
			return await _context.Orders
				.OrderByDescending(o => o.OrderDate)
				.ToListAsync();
		}

		// This is what the Checkout button calls
		[HttpPost]
		public async Task<IActionResult> PostOrder(Order order)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			_context.Orders.Add(order);

			// Clear the cart after order is saved
			var cartItems = await _context.CartItems.ToListAsync();
			_context.CartItems.RemoveRange(cartItems);

			await _context.SaveChangesAsync();

			return Ok(new { message = "Order processed successfully" });
		}
	}
}