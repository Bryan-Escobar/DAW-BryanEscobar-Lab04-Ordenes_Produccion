using Laboratorio_Ordenes_Produccion_Procesos.Models;
using Laboratorio_Ordenes_Produccion_Procesos.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio_Ordenes_Produccion_Procesos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<OrdenProduccion> Ordenes => Set<OrdenProduccion>();

        public DbSet<ProcesoFabricacion> Procesos => Set<ProcesoFabricacion>();

        public DbSet<OrdenProceso> OrdenesProcesos => Set<OrdenProceso>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProcesoFabricacion>(entidad =>
            {
                entidad.ToTable("ProcesosFabricacion");

                // NOCASE hace que el indice unico rechace tambien nombres que solo
                // difieren en mayusculas ("Corte" y "corte" se consideran duplicados).
                entidad.Property(p => p.Nombre)
                       .HasMaxLength(100)
                       .UseCollation("NOCASE");

                entidad.Property(p => p.Descripcion).HasMaxLength(500);

                entidad.HasIndex(p => p.Nombre)
                       .IsUnique()
                       .HasDatabaseName("IX_ProcesosFabricacion_Nombre");
            });

            modelBuilder.Entity<OrdenProduccion>(entidad =>
            {
                entidad.ToTable("OrdenesProduccion");

                entidad.Property(o => o.Codigo)
                       .HasMaxLength(20)
                       .UseCollation("NOCASE");

                entidad.Property(o => o.Producto).HasMaxLength(150);
                entidad.Property(o => o.Responsable).HasMaxLength(100);
                entidad.Property(o => o.Observaciones).HasMaxLength(500);

                // El estado se guarda como texto para que la base sea legible sin el modelo.
                entidad.Property(o => o.Estado)
                       .HasConversion<string>()
                       .HasMaxLength(20);

                entidad.HasIndex(o => o.Codigo)
                       .IsUnique()
                       .HasDatabaseName("IX_OrdenesProduccion_Codigo");
            });

            modelBuilder.Entity<OrdenProceso>(entidad =>
            {
                entidad.ToTable("OrdenesProcesos");

                // Clave compuesta: impide repetir el mismo proceso dentro de una misma orden.
                entidad.HasKey(op => new { op.OrdenProduccionId, op.ProcesoFabricacionId });

                entidad.Property(op => op.Observaciones).HasMaxLength(300);

                entidad.HasOne(op => op.OrdenProduccion)
                       .WithMany(o => o.OrdenesProcesos)
                       .HasForeignKey(op => op.OrdenProduccionId)
                       .OnDelete(DeleteBehavior.Cascade);

                // Restrict evita eliminar un proceso que todavia forma parte de alguna orden.
                entidad.HasOne(op => op.ProcesoFabricacion)
                       .WithMany(p => p.OrdenesProcesos)
                       .HasForeignKey(op => op.ProcesoFabricacionId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            SembrarDatos(modelBuilder);
        }

        private static void SembrarDatos(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProcesoFabricacion>().HasData(
                new ProcesoFabricacion
                {
                    Id = 1,
                    Nombre = "Corte",
                    Descripcion = "Corte de las piezas de cuero y material sintético según el molde del modelo.",
                    DuracionEstimadaHoras = 4,
                    Activo = true
                },
                new ProcesoFabricacion
                {
                    Id = 2,
                    Nombre = "Costura",
                    Descripcion = "Unión y pespunte de las piezas cortadas para formar el corte del zapato.",
                    DuracionEstimadaHoras = 6,
                    Activo = true
                },
                new ProcesoFabricacion
                {
                    Id = 3,
                    Nombre = "Ensamblado",
                    Descripcion = "Montado del corte sobre la horma y unión con la suela.",
                    DuracionEstimadaHoras = 5,
                    Activo = true
                },
                new ProcesoFabricacion
                {
                    Id = 4,
                    Nombre = "Control de calidad",
                    Descripcion = "Revisión de acabados, medidas y resistencia del calzado terminado.",
                    DuracionEstimadaHoras = 2,
                    Activo = true
                },
                new ProcesoFabricacion
                {
                    Id = 5,
                    Nombre = "Empaque",
                    Descripcion = "Etiquetado, encajado y preparación del producto para su despacho.",
                    DuracionEstimadaHoras = 1.5,
                    Activo = true
                });

            modelBuilder.Entity<OrdenProduccion>().HasData(
                new OrdenProduccion
                {
                    Id = 1,
                    Codigo = "OP-0001",
                    Producto = "Botín industrial de cuero negro",
                    Cantidad = 250,
                    FechaEmision = new DateTime(2026, 7, 5),
                    FechaEntregaEstimada = new DateTime(2026, 8, 10),
                    Responsable = "María Fernández",
                    Estado = EstadoOrden.EnProceso,
                    Observaciones = "Pedido para distribuidor mayorista de la zona norte."
                },
                new OrdenProduccion
                {
                    Id = 2,
                    Codigo = "OP-0002",
                    Producto = "Zapatilla deportiva de running",
                    Cantidad = 500,
                    FechaEmision = new DateTime(2026, 7, 12),
                    FechaEntregaEstimada = new DateTime(2026, 8, 25),
                    Responsable = "Carlos Jiménez",
                    Estado = EstadoOrden.Pendiente,
                    Observaciones = "Lote de temporada, pendiente de confirmar colores."
                },
                new OrdenProduccion
                {
                    Id = 3,
                    Codigo = "OP-0003",
                    Producto = "Sandalia casual de dama",
                    Cantidad = 120,
                    FechaEmision = new DateTime(2026, 6, 20),
                    FechaEntregaEstimada = new DateTime(2026, 7, 18),
                    Responsable = "Lucía Ramírez",
                    Estado = EstadoOrden.Completada,
                    Observaciones = "Entregada completa y sin observaciones de calidad."
                });

            modelBuilder.Entity<OrdenProceso>().HasData(
                // OP-0001: dos de cinco procesos completados (40 % de avance).
                new OrdenProceso { OrdenProduccionId = 1, ProcesoFabricacionId = 1, Secuencia = 1, Completado = true, FechaCompletado = new DateTime(2026, 7, 8) },
                new OrdenProceso { OrdenProduccionId = 1, ProcesoFabricacionId = 2, Secuencia = 2, Completado = true, FechaCompletado = new DateTime(2026, 7, 15) },
                new OrdenProceso { OrdenProduccionId = 1, ProcesoFabricacionId = 3, Secuencia = 3, Completado = false },
                new OrdenProceso { OrdenProduccionId = 1, ProcesoFabricacionId = 4, Secuencia = 4, Completado = false },
                new OrdenProceso { OrdenProduccionId = 1, ProcesoFabricacionId = 5, Secuencia = 5, Completado = false },

                // OP-0002: recien creada, sin avance.
                new OrdenProceso { OrdenProduccionId = 2, ProcesoFabricacionId = 1, Secuencia = 1, Completado = false },
                new OrdenProceso { OrdenProduccionId = 2, ProcesoFabricacionId = 2, Secuencia = 2, Completado = false },
                new OrdenProceso { OrdenProduccionId = 2, ProcesoFabricacionId = 5, Secuencia = 3, Completado = false },

                // OP-0003: todos los procesos completados.
                new OrdenProceso { OrdenProduccionId = 3, ProcesoFabricacionId = 1, Secuencia = 1, Completado = true, FechaCompletado = new DateTime(2026, 6, 24) },
                new OrdenProceso { OrdenProduccionId = 3, ProcesoFabricacionId = 2, Secuencia = 2, Completado = true, FechaCompletado = new DateTime(2026, 6, 29) },
                new OrdenProceso { OrdenProduccionId = 3, ProcesoFabricacionId = 3, Secuencia = 3, Completado = true, FechaCompletado = new DateTime(2026, 7, 4) },
                new OrdenProceso { OrdenProduccionId = 3, ProcesoFabricacionId = 4, Secuencia = 4, Completado = true, FechaCompletado = new DateTime(2026, 7, 9) },
                new OrdenProceso { OrdenProduccionId = 3, ProcesoFabricacionId = 5, Secuencia = 5, Completado = true, FechaCompletado = new DateTime(2026, 7, 12) });
        }
    }
}
