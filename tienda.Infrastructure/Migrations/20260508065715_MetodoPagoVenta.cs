using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace tienda.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MetodoPagoVenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetodoPago",
                table: "Ventas",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Venta_MetodoPago",
                table: "Ventas",
                sql: "\"MetodoPago\" IN ('Efectivo', 'Tarjeta', 'Transferencia')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Venta_MetodoPago",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "MetodoPago",
                table: "Ventas");
        }
    }
}
