using OnlineStore.Domain;
using Microsoft.EntityFrameworkCore;



namespace OnlineStore.Infrastructure.Data
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }

        // Table for Products
        public DbSet<Product> Products { get; set; }

        // Table for Shopping Cart (Requirement 3)
        public DbSet<CartItem> CartItems { get; set; }

        // NEW: Table for Orders (Requirement 4)
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed the 20 products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Gaming Laptop", Price = 1200, Description = "High performance laptop", Category = "Laptops", ImageUrl = "/images/laptop.jpg" },
                new Product { Id = 2, Name = "Smartphone Pro", Price = 999, Description = "Latest model with great camera", Category = "Phones", ImageUrl = "/images/phone.jpg" },
                new Product { Id = 3, Name = "Wireless Headphones", Price = 150, Description = "Noise cancelling", Category = "Accessories", ImageUrl = "/images/headphones.jpg" },
                new Product { Id = 4, Name = "Smart Watch", Price = 299, Description = "Track your health and notifications", Category = "Wearables", ImageUrl = "/images/watch.jpg" },
                new Product { Id = 5, Name = "Mechanical Keyboard", Price = 120, Description = "RGB backlit with tactile blue switches", Category = "Accessories", ImageUrl = "/images/keyboard.jpg" },
                new Product { Id = 6, Name = "4K Monitor 27\"", Price = 450, Description = "Ultra HD resolution for crisp visuals", Category = "Monitors", ImageUrl = "/images/monitor.jpg" },
                new Product { Id = 7, Name = "Tablet Air", Price = 599, Description = "Thin, light, and powerful for creativity", Category = "Tablets", ImageUrl = "/images/tablet.jpg" },
                new Product { Id = 8, Name = "External SSD 1TB", Price = 110, Description = "Super fast data transfer speeds", Category = "Storage", ImageUrl = "/images/storage.jpg" },
                new Product { Id = 9, Name = "Webcam HD", Price = 85, Description = "1080p resolution for clear video calls", Category = "Accessories", ImageUrl = "/images/webcam.jpg" },
                new Product { Id = 10, Name = "Gaming Mouse", Price = 75, Description = "Ultralight wireless mouse with 25k DPI", Category = "Accessories", ImageUrl = "/images/gamingmouse.jpg" },
                new Product { Id = 11, Name = "Bluetooth Speaker", Price = 130, Description = "Waterproof portable speaker with deep bass", Category = "Audio", ImageUrl = "/images/bluetoothspeaker.jpg" },
                new Product { Id = 12, Name = "DSLR Camera", Price = 899, Description = "Professional grade 24MP photography kit", Category = "Cameras", ImageUrl = "/images/dslrcamera.jpg" },
                new Product { Id = 13, Name = "Electric Scooter", Price = 499, Description = "Fast commuting with 25km range", Category = "Transport", ImageUrl = "/images/electricscooter.jpg" },
                new Product { Id = 14, Name = "VR Headset", Price = 399, Description = "Immersive gaming with high-res display", Category = "Gaming", ImageUrl = "/images/vrheadset.jpg" },
                new Product { Id = 15, Name = "Smart Home Hub", Price = 120, Description = "Control your home with voice commands", Category = "Smart Home", ImageUrl = "/images/homehub.jpg" },
                new Product { Id = 16, Name = "Graphic Tablet", Price = 250, Description = "Precision drawing for digital artists", Category = "Design", ImageUrl = "/images/graphictablet.jpg" },
                new Product { Id = 17, Name = "Wi-Fi 6 Router", Price = 180, Description = "Ultra-fast internet throughout your home", Category = "Networking", ImageUrl = "/images/wifirouter.jpg" },
                new Product { Id = 18, Name = "Fitness Tracker", Price = 45, Description = "Waterproof band with heart rate monitor", Category = "Wearables", ImageUrl = "/images/fitnesstracker.jpg" },
                new Product { Id = 19, Name = "USB-C Docking Station", Price = 150, Description = "Expand your laptop ports with one cable", Category = "Accessories", ImageUrl = "/images/dockingstation.jpg" },
                new Product { Id = 20, Name = "Microphone Pro", Price = 220, Description = "Studio quality condenser mic for streaming", Category = "Audio", ImageUrl = "/images/microphone.jpg" }
            );
        }
    }
}