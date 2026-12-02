using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HelloLocal.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryAndReviewModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TourExperience_TourExperienceId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_TourExperience_LocalGuide_LocalGuideId",
                table: "TourExperience");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TourExperience",
                table: "TourExperience");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocalGuide",
                table: "LocalGuide");

            migrationBuilder.RenameTable(
                name: "TourExperience",
                newName: "TourExperiences");

            migrationBuilder.RenameTable(
                name: "LocalGuide",
                newName: "LocalGuides");

            migrationBuilder.RenameIndex(
                name: "IX_TourExperience_LocalGuideId",
                table: "TourExperiences",
                newName: "IX_TourExperiences_LocalGuideId");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "TourExperiences",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TourExperiences",
                table: "TourExperiences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocalGuides",
                table: "LocalGuides",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TourExperienceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_TourExperiences_TourExperienceId",
                        column: x => x.TourExperienceId,
                        principalTable: "TourExperiences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TourExperiences_CategoryId",
                table: "TourExperiences",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_TourExperienceId",
                table: "Reviews",
                column: "TourExperienceId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TourExperiences_TourExperienceId",
                table: "Bookings",
                column: "TourExperienceId",
                principalTable: "TourExperiences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TourExperiences_Categories_CategoryId",
                table: "TourExperiences",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TourExperiences_LocalGuides_LocalGuideId",
                table: "TourExperiences",
                column: "LocalGuideId",
                principalTable: "LocalGuides",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_TourExperiences_TourExperienceId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_TourExperiences_Categories_CategoryId",
                table: "TourExperiences");

            migrationBuilder.DropForeignKey(
                name: "FK_TourExperiences_LocalGuides_LocalGuideId",
                table: "TourExperiences");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TourExperiences",
                table: "TourExperiences");

            migrationBuilder.DropIndex(
                name: "IX_TourExperiences_CategoryId",
                table: "TourExperiences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocalGuides",
                table: "LocalGuides");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "TourExperiences");

            migrationBuilder.RenameTable(
                name: "TourExperiences",
                newName: "TourExperience");

            migrationBuilder.RenameTable(
                name: "LocalGuides",
                newName: "LocalGuide");

            migrationBuilder.RenameIndex(
                name: "IX_TourExperiences_LocalGuideId",
                table: "TourExperience",
                newName: "IX_TourExperience_LocalGuideId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TourExperience",
                table: "TourExperience",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocalGuide",
                table: "LocalGuide",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_TourExperience_TourExperienceId",
                table: "Bookings",
                column: "TourExperienceId",
                principalTable: "TourExperience",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TourExperience_LocalGuide_LocalGuideId",
                table: "TourExperience",
                column: "LocalGuideId",
                principalTable: "LocalGuide",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
