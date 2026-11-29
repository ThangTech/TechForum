using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechForum.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMediaReviewStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReviewStatus",
                table: "MediaAssets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReviewedAtUtc",
                table: "MediaAssets",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewedById",
                table: "MediaAssets",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MediaAssets_ReviewStatus_CreatedAtUtc",
                table: "MediaAssets",
                columns: new[] { "ReviewStatus", "CreatedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MediaAssets_ReviewStatus_CreatedAtUtc",
                table: "MediaAssets");

            migrationBuilder.DropColumn(
                name: "ReviewStatus",
                table: "MediaAssets");

            migrationBuilder.DropColumn(
                name: "ReviewedAtUtc",
                table: "MediaAssets");

            migrationBuilder.DropColumn(
                name: "ReviewedById",
                table: "MediaAssets");
        }
    }
}
