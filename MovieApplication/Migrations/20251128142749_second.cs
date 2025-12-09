using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieApplication.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("0a387dfd-e598-45c0-822a-fbed0727a4b6"), "Action" },
                    { new Guid("ee5c2ad1-6395-4d4d-a27f-feb0a47929f2"), "Comedy" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Title" },
                values: new object[,]
                {
                    { new Guid("66e7426e-f5f8-44c0-a5a9-956fc49bc509"), "Action Movie 1" },
                    { new Guid("864c9581-1a20-4dfb-87ca-4e7669ad5075"), "Funny Movie 1" }
                });

            migrationBuilder.InsertData(
                table: "MovieGenres",
                columns: new[] { "GenresId", "MoviesId" },
                values: new object[,]
                {
                    { new Guid("0a387dfd-e598-45c0-822a-fbed0727a4b6"), new Guid("66e7426e-f5f8-44c0-a5a9-956fc49bc509") },
                    { new Guid("ee5c2ad1-6395-4d4d-a27f-feb0a47929f2"), new Guid("864c9581-1a20-4dfb-87ca-4e7669ad5075") }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "MovieId", "Rating" },
                values: new object[,]
                {
                    { new Guid("72cafed4-d2c7-40e3-8db0-b7dea2917a8e"), "Really funny movie!", new Guid("864c9581-1a20-4dfb-87ca-4e7669ad5075"), 7 },
                    { new Guid("a3392761-7476-497e-adda-5e4ac56d68ce"), "Great action scenes!", new Guid("66e7426e-f5f8-44c0-a5a9-956fc49bc509"), 8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MovieGenres",
                keyColumns: new[] { "GenresId", "MoviesId" },
                keyValues: new object[] { new Guid("0a387dfd-e598-45c0-822a-fbed0727a4b6"), new Guid("66e7426e-f5f8-44c0-a5a9-956fc49bc509") });

            migrationBuilder.DeleteData(
                table: "MovieGenres",
                keyColumns: new[] { "GenresId", "MoviesId" },
                keyValues: new object[] { new Guid("ee5c2ad1-6395-4d4d-a27f-feb0a47929f2"), new Guid("864c9581-1a20-4dfb-87ca-4e7669ad5075") });

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: new Guid("72cafed4-d2c7-40e3-8db0-b7dea2917a8e"));

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: new Guid("a3392761-7476-497e-adda-5e4ac56d68ce"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("0a387dfd-e598-45c0-822a-fbed0727a4b6"));

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: new Guid("ee5c2ad1-6395-4d4d-a27f-feb0a47929f2"));

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: new Guid("66e7426e-f5f8-44c0-a5a9-956fc49bc509"));

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: new Guid("864c9581-1a20-4dfb-87ca-4e7669ad5075"));
        }
    }
}
