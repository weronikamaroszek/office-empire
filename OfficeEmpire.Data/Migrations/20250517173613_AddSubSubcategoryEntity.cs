using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OfficeEmpire.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSubSubcategoryEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdSubSubcategory",
                table: "Product",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SubSubcategory",
                columns: table => new
                {
                    IdSubSubcategory = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdSubcategory = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubSubcategory", x => x.IdSubSubcategory);
                    table.ForeignKey(
                        name: "FK_SubSubcategory_Subcategory_IdSubcategory",
                        column: x => x.IdSubcategory,
                        principalTable: "Subcategory",
                        principalColumn: "IdSubcategory",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Product_IdSubSubcategory",
                table: "Product",
                column: "IdSubSubcategory");

            migrationBuilder.CreateIndex(
                name: "IX_SubSubcategory_IdSubcategory",
                table: "SubSubcategory",
                column: "IdSubcategory");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_SubSubcategory_IdSubSubcategory",
                table: "Product",
                column: "IdSubSubcategory",
                principalTable: "SubSubcategory",
                principalColumn: "IdSubSubcategory");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_SubSubcategory_IdSubSubcategory",
                table: "Product");

            migrationBuilder.DropTable(
                name: "SubSubcategory");

            migrationBuilder.DropIndex(
                name: "IX_Product_IdSubSubcategory",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "IdSubSubcategory",
                table: "Product");
        }
    }
}
