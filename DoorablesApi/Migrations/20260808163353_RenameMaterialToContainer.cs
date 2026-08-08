using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoorablesApi.Migrations
{
    /// <inheritdoc />
    public partial class RenameMaterialToContainer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Material",
                table: "Items",
                newName: "Container");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Container",
                table: "Items",
                newName: "Material");
        }
    }
}
