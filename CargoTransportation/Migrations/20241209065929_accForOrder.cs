using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoTransportation.Migrations
{
    /// <inheritdoc />
    public partial class accForOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "recipient",
                table: "orders");

            migrationBuilder.AddColumn<int>(
                name: "idCustomerAccount",
                table: "orders",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "idCustomerAccount",
                table: "orders");

            migrationBuilder.AddColumn<string>(
                name: "recipient",
                table: "orders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
