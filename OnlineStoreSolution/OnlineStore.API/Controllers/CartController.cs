using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Infrastructure.Data;
using OnlineStore.Domain;

namespace OnlineStore.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CartController : ControllerBase
	{
		private readonly StoreDbContext _context;

		public CartController(StoreDbContext context)
		{
			_context = context;
		}

		// --- CART METHODS ---

		// GET: api/cart
		[HttpGet]
		public async Task<ActionResult<IEnumerable<CartItem>>> GetCartItems()
		{
			return await _context.CartItems.ToListAsync();
		}

		// POST: api/cart
		[HttpPost]
		public async Task<ActionResult<CartItem>> PostCartItem(CartItem cartItem)
		{
			var existingItem = await _context.CartItems
				.FirstOrDefaultAsync(c => c.ProductId == cartItem.ProductId);

			if (existingItem != null)
			{
				existingItem.Quantity += 1;
				_context.Entry(existingItem).State = EntityState.Modified;
			}
			else
			{
				_context.CartItems.Add(cartItem);
			}

			await _context.SaveChangesAsync();
			return Ok(cartItem);
		}

		// PUT: api/cart/5
		[HttpPut("{id}")]
		public async Task<IActionResult> PutCartItem(int id, [FromBody] int quantity)
		{
			var cartItem = await _context.CartItems.FindAsync(id);
			if (cartItem == null) return NotFound();

			cartItem.Quantity = quantity;

			if (cartItem.Quantity <= 0)
				_context.CartItems.Remove(cartItem);
			else
				_context.Entry(cartItem).State = EntityState.Modified;

			await _context.SaveChangesAsync();
			return NoContent();
		}

		// DELETE: api/cart/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteCartItem(int id)
		{
			var cartItem = await _context.CartItems.FindAsync(id);
			if (cartItem == null) return NotFound();

			_context.CartItems.Remove(cartItem);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// --- ORDER & CHECKOUT METHODS ---

		// POST: api/cart/checkout
		// This is the method that saves your order to the database
		[HttpPost("checkout")]
		public async Task<ActionResult<Order>> PlaceOrder(Order order)
		{
			if (order == null) return BadRequest("Order data is null");

			// 1. Add the order to the Orders table
			_context.Orders.Add(order);

			// 2. Clear the cart after successful checkout
			var cartItems = await _context.CartItems.ToListAsync();
			_context.CartItems.RemoveRange(cartItems);

			await _context.SaveChangesAsync();
			return Ok(order);
		}

		// GET: api/cart/orders
		// This is what your Admin page uses to "View Customer Orders"
		[HttpGet("orders")]
		public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
		{
			return await _context.Orders.OrderByDescending(o => o.OrderDate).ToListAsync();
		}
	}
}