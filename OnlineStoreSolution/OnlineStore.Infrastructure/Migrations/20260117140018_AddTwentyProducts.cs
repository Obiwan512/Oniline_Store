using Microsoft.EntityFrameworkCore.Migrations;
using OnlineStore.Infrastructure.Data;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTwentyProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 4, "Wearables", "Track your health and notifications", "/images/watch.jpg", "Smart Watch", 299m },
                    { 5, "Accessories", "RGB backlit with tactile blue switches", "/images/keyboard.jpg", "Mechanical Keyboard", 120m },
                    { 6, "Monitors", "Ultra HD resolution for crisp visuals", "/images/monitor.jpg", "4K Monitor 27\"", 450m },
                    { 7, "Tablets", "Thin, light, and powerful for creativity", "/images/tablet.jpg", "Tablet Air", 599m },
                    { 8, "Storage", "Super fast data transfer speeds", "/images/storage.jpg", "External SSD 1TB", 110m },
                    { 9, "Accessories", "1080p resolution for clear video calls", "/images/webcam.jpg", "Webcam HD", 85m },
                    { 10, "Accessories", "Ultralight wireless mouse with 25k DPI", "https://placehold.co/600x400?text=Gaming+Mouse", "Gaming Mouse", 75m },
                    { 11, "Audio", "Waterproof portable speaker with deep bass", "https://placehold.co/600x400?text=Speaker", "Bluetooth Speaker", 130m },
                    { 12, "Cameras", "Professional grade 24MP photography kit", "https://placehold.co/600x400?text=DSLR+Camera", "DSLR Camera", 899m },
                    { 13, "Transport", "Fast commuting with 25km range", "https://placehold.co/600x400?text=Scooter", "Electric Scooter", 499m },
                    { 14, "Gaming", "Immersive gaming with high-res display", "https://placehold.co/600x400?text=VR+Headset", "VR Headset", 399m },
                    { 15, "Smart Home", "Control your home with voice commands", "https://placehold.co/600x400?text=Home+Hub", "Smart Home Hub", 120m },
                    { 16, "Design", "Precision drawing for digital artists", "https://placehold.co/600x400?text=Graphic+Tablet", "Graphic Tablet", 250m },
                    { 17, "Networking", "Ultra-fast internet throughout your home", "https://placehold.co/600x400?text=Router", "Wi-Fi 6 Router", 180m },
                    { 18, "Wearables", "Waterproof band with heart rate monitor", "https://placehold.co/600x400?text=Fitness+Band", "Fitness Tracker", 45m },
                    { 19, "Accessories", "Expand your laptop ports with one cable", "https://placehold.co/600x400?text=Docking+Station", "USB-C Docking Station", 150m },
                    { 20, "Audio", "Studio quality condenser mic for streaming", "https://placehold.co/600x400?text=Microphone", "Microphone Pro", 220m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
