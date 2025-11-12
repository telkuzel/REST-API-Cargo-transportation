using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoTransportation.Migrations
{
    /// <inheritdoc />
    public partial class AccUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TransportUnit_drivers_Driverid",
                table: "TransportUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportUnit_orders_Orderid",
                table: "TransportUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_TransportUnit_trucks_Truckid",
                table: "TransportUnit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TransportUnit",
                table: "TransportUnit");

            migrationBuilder.RenameTable(
                name: "TransportUnit",
                newName: "transportUnits");

            migrationBuilder.RenameIndex(
                name: "IX_TransportUnit_Truckid",
                table: "transportUnits",
                newName: "IX_transportUnits_Truckid");

            migrationBuilder.RenameIndex(
                name: "IX_TransportUnit_Orderid",
                table: "transportUnits",
                newName: "IX_transportUnits_Orderid");

            migrationBuilder.RenameIndex(
                name: "IX_TransportUnit_Driverid",
                table: "transportUnits",
                newName: "IX_transportUnits_Driverid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_transportUnits",
                table: "transportUnits",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_transportUnits_drivers_Driverid",
                table: "transportUnits",
                column: "Driverid",
                principalTable: "drivers",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_transportUnits_orders_Orderid",
                table: "transportUnits",
                column: "Orderid",
                principalTable: "orders",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_transportUnits_trucks_Truckid",
                table: "transportUnits",
                column: "Truckid",
                principalTable: "trucks",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_transportUnits_drivers_Driverid",
                table: "transportUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_transportUnits_orders_Orderid",
                table: "transportUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_transportUnits_trucks_Truckid",
                table: "transportUnits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_transportUnits",
                table: "transportUnits");

            migrationBuilder.RenameTable(
                name: "transportUnits",
                newName: "TransportUnit");

            migrationBuilder.RenameIndex(
                name: "IX_transportUnits_Truckid",
                table: "TransportUnit",
                newName: "IX_TransportUnit_Truckid");

            migrationBuilder.RenameIndex(
                name: "IX_transportUnits_Orderid",
                table: "TransportUnit",
                newName: "IX_TransportUnit_Orderid");

            migrationBuilder.RenameIndex(
                name: "IX_transportUnits_Driverid",
                table: "TransportUnit",
                newName: "IX_TransportUnit_Driverid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransportUnit",
                table: "TransportUnit",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_TransportUnit_drivers_Driverid",
                table: "TransportUnit",
                column: "Driverid",
                principalTable: "drivers",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_TransportUnit_orders_Orderid",
                table: "TransportUnit",
                column: "Orderid",
                principalTable: "orders",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_TransportUnit_trucks_Truckid",
                table: "TransportUnit",
                column: "Truckid",
                principalTable: "trucks",
                principalColumn: "id");
        }
    }
}
