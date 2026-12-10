using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PustokMvcApp.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedSliders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: new Guid("1f7463ca-1463-49bc-8f12-012faa6f2487"));

            migrationBuilder.DeleteData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: new Guid("ed462fa6-5d8f-4b92-bbf4-f93163ef2df9"));

            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "ButtonText", "ButtonUrl", "Description", "ImageUrl", "Order", "Title" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "$78.09 - Order Now!", "/Shop", "Cover Up Front Of Books And Leave Summary", "home-slider-1-ai.png", 1, "H.G. Wells <br /> De Vengeance" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Shop Now", "/Shop", "Discover New Stories And Classics", "home-slider-2-ai.png", 2, "I Love With <br /> Books" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.InsertData(
                table: "Sliders",
                columns: new[] { "Id", "ButtonText", "ButtonUrl", "Description", "ImageUrl", "Order", "Title" },
                values: new object[,]
                {
                    { new Guid("1f7463ca-1463-49bc-8f12-012faa6f2487"), "$78.09 - Order Now!", "/Shop", "Cover Up Front Of Books And Leave Summary", "home-slider-1-ai.png", 1, "H.G. Wells <br /> De Vengeance" },
                    { new Guid("ed462fa6-5d8f-4b92-bbf4-f93163ef2df9"), "Shop Now", "/Shop", "Discover New Stories And Classics", "home-slider-2-ai.png", 2, "I Love With <br /> Books" }
                });
        }
    }
}
