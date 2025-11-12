using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoTransportation.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "accounts",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    login = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dateDelete = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_accounts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cargos",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    weight = table.Column<float>(type: "real", nullable: false),
                    dateDelete = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cargos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "trucks",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    brand = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    loadCapacity = table.Column<float>(type: "real", nullable: false),
                    plate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    isOnOrder = table.Column<bool>(type: "bit", nullable: false),
                    DateDelete = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trucks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "drivers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    surname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    midlename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    phoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LicenseCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    driveExperience = table.Column<int>(type: "int", nullable: false),
                    isCanWork = table.Column<bool>(type: "bit", nullable: false),
                    isOnOrder = table.Column<bool>(type: "bit", nullable: false),
                    idAccount = table.Column<int>(type: "int", nullable: false),
                    accountid = table.Column<int>(type: "int", nullable: false),
                    DateDelete = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_drivers", x => x.id);
                    table.ForeignKey(
                        name: "FK_drivers_accounts_accountid",
                        column: x => x.accountid,
                        principalTable: "accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    recipient = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    departureCity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    arrivalCity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    isComplete = table.Column<bool>(type: "bit", nullable: false),
                    idCargo = table.Column<int>(type: "int", nullable: false),
                    DateDelete = table.Column<DateTime>(type: "datetime2", nullable: false),
                    cargoid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.id);
                    table.ForeignKey(
                        name: "FK_orders_cargos_cargoid",
                        column: x => x.cargoid,
                        principalTable: "cargos",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "TransportUnit",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idDriver = table.Column<int>(type: "int", nullable: true),
                    idTruck = table.Column<int>(type: "int", nullable: true),
                    idOrder = table.Column<int>(type: "int", nullable: true),
                    DateDelete = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Truckid = table.Column<int>(type: "int", nullable: true),
                    Driverid = table.Column<int>(type: "int", nullable: true),
                    Orderid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportUnit", x => x.id);
                    table.ForeignKey(
                        name: "FK_TransportUnit_drivers_Driverid",
                        column: x => x.Driverid,
                        principalTable: "drivers",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_TransportUnit_orders_Orderid",
                        column: x => x.Orderid,
                        principalTable: "orders",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_TransportUnit_trucks_Truckid",
                        column: x => x.Truckid,
                        principalTable: "trucks",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_drivers_accountid",
                table: "drivers",
                column: "accountid");

            migrationBuilder.CreateIndex(
                name: "IX_orders_cargoid",
                table: "orders",
                column: "cargoid");

            migrationBuilder.CreateIndex(
                name: "IX_TransportUnit_Driverid",
                table: "TransportUnit",
                column: "Driverid");

            migrationBuilder.CreateIndex(
                name: "IX_TransportUnit_Orderid",
                table: "TransportUnit",
                column: "Orderid");

            migrationBuilder.CreateIndex(
                name: "IX_TransportUnit_Truckid",
                table: "TransportUnit",
                column: "Truckid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransportUnit");

            migrationBuilder.DropTable(
                name: "drivers");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "trucks");

            migrationBuilder.DropTable(
                name: "accounts");

            migrationBuilder.DropTable(
                name: "cargos");
        }
    }
}
