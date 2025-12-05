using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Persistence
{
    

    public class ApplicationDbContext : DbContext
    {
        // Mapeo de Entidades a Tablas (DbSet)
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<TipoDocumento> TipoDocumentos { get; set; }
        public DbSet<Compra> Compras { get; set; }

        // Constructor para la inyección de dependencias (se usará en el proyecto Api)
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Configuración de la Conexión a SQLite
        // Si no usas inyección de dependencias, puedes usar este método
        /* protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Se crea el archivo de base de datos 'RiosDelDesierto.db' en la carpeta de ejecución
            optionsBuilder.UseSqlite("Data Source=RiosDelDesierto.db");
        }
        */

        // Configuración del Modelado de Datos (Mapping)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Relación Cliente -> TipoDocumento
            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.TipoDocumento)
                .WithMany(td => td.Clientes)
                .HasForeignKey(c => c.TipoDocumentoId);

            // 2. Definición del índice único para la búsqueda
           // La consulta de clientes es por "número de documento" [cite: 10]
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.NumeroDocumento)
                .IsUnique();

            // 3. Relación Compra -> Cliente
            modelBuilder.Entity<Compra>()
                .HasOne(c => c.Cliente)
                .WithMany(cl => cl.Compras)
                .HasForeignKey(c => c.ClienteId);

            // 4. Seed Data (Carga de datos iniciales)
            // Se necesita tener "suficientes datos" para pruebas [cite: 28] y los tipos de documentos[cite: 7].
            modelBuilder.Entity<TipoDocumento>().HasData(
                new TipoDocumento { TipoDocumentoId = 1, Codigo = "NIT", Descripcion = "Número de Identificación Tributaria" },
                new TipoDocumento { TipoDocumentoId = 2, Codigo = "CC", Descripcion = "Cédula de Ciudadanía" },
                new TipoDocumento { TipoDocumentoId = 3, Codigo = "PASS", Descripcion = "Pasaporte" }
            );

            // Aquí iría el Seed Data para Clientes y Compras (ver paso siguiente).
            // Definición de variables para la prueba
            var fechaHaceUnMes = DateTime.Now.AddMonths(-1).Date;
            var fechaReciente = DateTime.Now.Date;

            // 1. Clientes
            modelBuilder.Entity<Cliente>().HasData(
                // CLIENTE 1: Fidelizable (Compras > 5'000.000 COP en el último mes)
                new Cliente
                {
                    ClienteId = 1,
                    TipoDocumentoId = 2, // CC
                    NumeroDocumento = "1012345678",
                    Nombre = "Ana",
                    Apellido = "Martínez",
                    Correo = "ana.martinez@email.com",
                    Telefono = "3001234567"
                },
                // CLIENTE 2: No Fidelizable (Compras menores a 5'000.000 COP)
                new Cliente
                {
                    ClienteId = 2,
                    TipoDocumentoId = 1, // NIT
                    NumeroDocumento = "9009876543",
                    Nombre = "Ríos del Desierto",
                    Apellido = "SAS",
                    Correo = "contacto@riosdeldesierto.com",
                    Telefono = "6011112233"
                },
                // CLIENTE 3: No Fidelizable (Búsqueda única para la API)
                new Cliente
                {
                    ClienteId = 3,
                    TipoDocumentoId = 3, // PASS
                    NumeroDocumento = "P459876",
                    Nombre = "Pedro",
                    Apellido = "Gómez",
                    Correo = "pedro.gomez@email.com",
                    Telefono = "3159876543"
                }
            );

            // 2. Compras
            modelBuilder.Entity<Compra>().HasData(
                // Compras del CLIENTE 1 (Fidelizable) - Suma total: 6.500.000 COP (dentro del último mes)
                new Compra
                {
                    CompraId = 1,
                    ClienteId = 1,
                    FechaCompra = fechaReciente.AddDays(-5), // Reciente
                    MontoTotal = 3000000,
                    Descripcion = "Compra de equipos de alta gama"
                },
                new Compra
                {
                    CompraId = 2,
                    ClienteId = 1,
                    FechaCompra = fechaReciente.AddDays(-15), // Reciente
                    MontoTotal = 3500000,
                    Descripcion = "Servicio de consultoría especializada"
                },
                // Compras del CLIENTE 2 (No Fidelizable) - Suma total: 1.200.000 COP (dentro del último mes)
                new Compra
                {
                    CompraId = 3,
                    ClienteId = 2,
                    FechaCompra = fechaReciente.AddDays(-10),
                    MontoTotal = 1200000,
                    Descripcion = "Material de oficina"
                },
                // Compra antigua (No debe sumar para fidelización)
                new Compra
                {
                    CompraId = 4,
                    ClienteId = 1,
                    FechaCompra = fechaHaceUnMes.AddDays(-5), // Más de un mes
                    MontoTotal = 10000000,
                    Descripcion = "Compra de vehículo corporativo (Antigua)"
                }
            );
            base.OnModelCreating(modelBuilder);
        }
    }
}
