using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIngredientsImagesAndDishAttributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Dishes",
                table: "Dishes");

            migrationBuilder.DropIndex(
                name: "IX_Dishes_Name",
                table: "Dishes");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Dishes");

            migrationBuilder.RenameTable(
                name: "Dishes",
                newName: "dishes");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "dishes",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "dishes",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "dishes",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "WeightGrams",
                table: "dishes",
                newName: "weight_grams");

            migrationBuilder.RenameColumn(
                name: "IsVegetarian",
                table: "dishes",
                newName: "is_vegetarian");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "dishes",
                newName: "created_at");

            migrationBuilder.AddColumn<string>(
                name: "attributes",
                table: "dishes",
                type: "jsonb",
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "dishes",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "title",
                table: "dishes",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                table: "dishes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "pk_dishes",
                table: "dishes",
                column: "id");

            migrationBuilder.CreateTable(
                name: "dish_images",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    dish_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dish_images", x => x.id);
                    table.ForeignKey(
                        name: "fk_dish_images_dishes_dish_id",
                        column: x => x.dish_id,
                        principalTable: "dishes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ingredients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ingredients", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dish_ingredients",
                columns: table => new
                {
                    dish_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ingredient_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dish_ingredients", x => new { x.dish_id, x.ingredient_id });
                    table.ForeignKey(
                        name: "fk_dish_ingredients_dishes_dish_id",
                        column: x => x.dish_id,
                        principalTable: "dishes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_dish_ingredients_ingredients_ingredient_id",
                        column: x => x.ingredient_id,
                        principalTable: "ingredients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_dishes_title",
                table: "dishes",
                column: "title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_dish_images_dish_id",
                table: "dish_images",
                column: "dish_id");

            migrationBuilder.CreateIndex(
                name: "ix_dish_ingredients_ingredient_id",
                table: "dish_ingredients",
                column: "ingredient_id");

            migrationBuilder.CreateIndex(
                name: "ix_ingredients_name",
                table: "ingredients",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dish_images");

            migrationBuilder.DropTable(
                name: "dish_ingredients");

            migrationBuilder.DropTable(
                name: "ingredients");

            migrationBuilder.DropPrimaryKey(
                name: "pk_dishes",
                table: "dishes");

            migrationBuilder.DropIndex(
                name: "ix_dishes_title",
                table: "dishes");

            migrationBuilder.DropColumn(
                name: "attributes",
                table: "dishes");

            migrationBuilder.DropColumn(
                name: "description",
                table: "dishes");

            migrationBuilder.DropColumn(
                name: "title",
                table: "dishes");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "dishes");

            migrationBuilder.RenameTable(
                name: "dishes",
                newName: "Dishes");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "Dishes",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "category",
                table: "Dishes",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Dishes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "weight_grams",
                table: "Dishes",
                newName: "WeightGrams");

            migrationBuilder.RenameColumn(
                name: "is_vegetarian",
                table: "Dishes",
                newName: "IsVegetarian");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Dishes",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Dishes",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Dishes",
                table: "Dishes",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_Name",
                table: "Dishes",
                column: "Name",
                unique: true);
        }
    }
}
