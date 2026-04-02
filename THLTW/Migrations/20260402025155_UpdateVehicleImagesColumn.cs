using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace THLTW.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVehicleImagesColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DanhSachHinhAnh",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DanhSachHinhAnh",
                table: "Vehicles");
        }
    }
}
