using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Laboratorio_Ordenes_Produccion_Procesos.Migrations
{
    /// <inheritdoc />
    public partial class InicialSqlite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OrdenesProduccion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, collation: "NOCASE"),
                    Producto = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Cantidad = table.Column<int>(type: "INTEGER", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FechaEntregaEstimada = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Responsable = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Estado = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Observaciones = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesProduccion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProcesosFabricacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, collation: "NOCASE"),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    DuracionEstimadaHoras = table.Column<double>(type: "REAL", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcesosFabricacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrdenesProcesos",
                columns: table => new
                {
                    OrdenProduccionId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProcesoFabricacionId = table.Column<int>(type: "INTEGER", nullable: false),
                    Secuencia = table.Column<int>(type: "INTEGER", nullable: false),
                    Completado = table.Column<bool>(type: "INTEGER", nullable: false),
                    FechaCompletado = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Observaciones = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenesProcesos", x => new { x.OrdenProduccionId, x.ProcesoFabricacionId });
                    table.ForeignKey(
                        name: "FK_OrdenesProcesos_OrdenesProduccion_OrdenProduccionId",
                        column: x => x.OrdenProduccionId,
                        principalTable: "OrdenesProduccion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrdenesProcesos_ProcesosFabricacion_ProcesoFabricacionId",
                        column: x => x.ProcesoFabricacionId,
                        principalTable: "ProcesosFabricacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "OrdenesProduccion",
                columns: new[] { "Id", "Cantidad", "Codigo", "Estado", "FechaEmision", "FechaEntregaEstimada", "Observaciones", "Producto", "Responsable" },
                values: new object[,]
                {
                    { 1, 250, "OP-0001", "EnProceso", new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pedido para distribuidor mayorista de la zona norte.", "Botín industrial de cuero negro", "María Fernández" },
                    { 2, 500, "OP-0002", "Pendiente", new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lote de temporada, pendiente de confirmar colores.", "Zapatilla deportiva de running", "Carlos Jiménez" },
                    { 3, 120, "OP-0003", "Completada", new DateTime(2026, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Entregada completa y sin observaciones de calidad.", "Sandalia casual de dama", "Lucía Ramírez" }
                });

            migrationBuilder.InsertData(
                table: "ProcesosFabricacion",
                columns: new[] { "Id", "Activo", "Descripcion", "DuracionEstimadaHoras", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Corte de las piezas de cuero y material sintético según el molde del modelo.", 4.0, "Corte" },
                    { 2, true, "Unión y pespunte de las piezas cortadas para formar el corte del zapato.", 6.0, "Costura" },
                    { 3, true, "Montado del corte sobre la horma y unión con la suela.", 5.0, "Ensamblado" },
                    { 4, true, "Revisión de acabados, medidas y resistencia del calzado terminado.", 2.0, "Control de calidad" },
                    { 5, true, "Etiquetado, encajado y preparación del producto para su despacho.", 1.5, "Empaque" }
                });

            migrationBuilder.InsertData(
                table: "OrdenesProcesos",
                columns: new[] { "OrdenProduccionId", "ProcesoFabricacionId", "Completado", "FechaCompletado", "Observaciones", "Secuencia" },
                values: new object[,]
                {
                    { 1, 1, true, new DateTime(2026, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1 },
                    { 1, 2, true, new DateTime(2026, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2 },
                    { 1, 3, false, null, null, 3 },
                    { 1, 4, false, null, null, 4 },
                    { 1, 5, false, null, null, 5 },
                    { 2, 1, false, null, null, 1 },
                    { 2, 2, false, null, null, 2 },
                    { 2, 5, false, null, null, 3 },
                    { 3, 1, true, new DateTime(2026, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1 },
                    { 3, 2, true, new DateTime(2026, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2 },
                    { 3, 3, true, new DateTime(2026, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3 },
                    { 3, 4, true, new DateTime(2026, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 4 },
                    { 3, 5, true, new DateTime(2026, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProcesos_ProcesoFabricacionId",
                table: "OrdenesProcesos",
                column: "ProcesoFabricacionId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesProduccion_Codigo",
                table: "OrdenesProduccion",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcesosFabricacion_Nombre",
                table: "ProcesosFabricacion",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrdenesProcesos");

            migrationBuilder.DropTable(
                name: "OrdenesProduccion");

            migrationBuilder.DropTable(
                name: "ProcesosFabricacion");
        }
    }
}
