using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TipoDocumentos",
                columns: table => new
                {
                    TipoDocumentoId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Codigo = table.Column<string>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDocumentos", x => x.TipoDocumentoId);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    ClienteId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TipoDocumentoId = table.Column<int>(type: "INTEGER", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "TEXT", nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    Apellido = table.Column<string>(type: "TEXT", nullable: false),
                    Correo = table.Column<string>(type: "TEXT", nullable: false),
                    Telefono = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.ClienteId);
                    table.ForeignKey(
                        name: "FK_Clientes_TipoDocumentos_TipoDocumentoId",
                        column: x => x.TipoDocumentoId,
                        principalTable: "TipoDocumentos",
                        principalColumn: "TipoDocumentoId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Compras",
                columns: table => new
                {
                    CompraId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClienteId = table.Column<int>(type: "INTEGER", nullable: false),
                    FechaCompra = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MontoTotal = table.Column<decimal>(type: "TEXT", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Compras", x => x.CompraId);
                    table.ForeignKey(
                        name: "FK_Compras_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "ClienteId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TipoDocumentos",
                columns: new[] { "TipoDocumentoId", "Codigo", "Descripcion" },
                values: new object[,]
                {
                    { 1, "NIT", "Número de Identificación Tributaria" },
                    { 2, "CC", "Cédula de Ciudadanía" },
                    { 3, "PASS", "Pasaporte" }
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "ClienteId", "Apellido", "Correo", "Nombre", "NumeroDocumento", "Telefono", "TipoDocumentoId" },
                values: new object[,]
                {
                    { 1, "Martínez", "ana.martinez@email.com", "Ana", "1012345678", "3001234567", 2 },
                    { 2, "SAS", "contacto@riosdeldesierto.com", "Ríos del Desierto", "9009876543", "6011112233", 1 },
                    { 3, "Gómez", "pedro.gomez@email.com", "Pedro", "P459876", "3159876543", 3 }
                });

            migrationBuilder.InsertData(
                table: "Compras",
                columns: new[] { "CompraId", "ClienteId", "Descripcion", "FechaCompra", "MontoTotal" },
                values: new object[,]
                {
                    { 1, 1, "Compra de equipos de alta gama", new DateTime(2025, 11, 29, 0, 0, 0, 0, DateTimeKind.Local), 3000000m },
                    { 2, 1, "Servicio de consultoría especializada", new DateTime(2025, 11, 19, 0, 0, 0, 0, DateTimeKind.Local), 3500000m },
                    { 3, 2, "Material de oficina", new DateTime(2025, 11, 24, 0, 0, 0, 0, DateTimeKind.Local), 1200000m },
                    { 4, 1, "Compra de vehículo corporativo (Antigua)", new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Local), 10000000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_NumeroDocumento",
                table: "Clientes",
                column: "NumeroDocumento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_TipoDocumentoId",
                table: "Clientes",
                column: "TipoDocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Compras_ClienteId",
                table: "Compras",
                column: "ClienteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Compras");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "TipoDocumentos");
        }
    }
}
