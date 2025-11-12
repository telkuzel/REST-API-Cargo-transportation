using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoTransportation.Migrations
{
    /// <inheritdoc />
    public partial class fixDriver : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_drivers_accounts_accountid",
                table: "drivers");

            migrationBuilder.AlterColumn<int>(
                name: "accountid",
                table: "drivers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_drivers_accounts_accountid",
                table: "drivers",
                column: "accountid",
                principalTable: "accounts",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_drivers_accounts_accountid",
                table: "drivers");

            migrationBuilder.AlterColumn<int>(
                name: "accountid",
                table: "drivers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_drivers_accounts_accountid",
                table: "drivers",
                column: "accountid",
                principalTable: "accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
