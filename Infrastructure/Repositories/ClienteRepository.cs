using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Infrastructure.Persistence;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly ApplicationDbContext _context;

        public ClienteRepository(ApplicationDbContext context)
        {
            // El DbContext se inyectará aquí (lo configuraremos en el proyecto API)
            _context = context;
        }

        // 1. Implementación para la consulta de la API (Requerimiento 10)
        public async Task<Cliente> GetByDocumentoAsync(string numeroDocumento)
        {
            // Usamos EF Core para buscar el cliente y cargamos explícitamente las compras
            // y el tipo de documento asociado (eager loading)
            return await _context.Clientes
                                 .Include(c => c.TipoDocumento)
                                 .Include(c => c.Compras)
                                 .FirstOrDefaultAsync(c => c.NumeroDocumento == numeroDocumento);
        }

        // 2. Implementación para la Fidelización (Requerimiento 18)
        public async Task<List<Cliente>> GetClientesFidelizablesAsync(DateTime fechaInicio, decimal montoMinimo)
        {
            // Usamos LINQ en EF Core para agrupar las compras por cliente y sumar el monto
            // dentro del periodo de tiempo especificado (último mes) y filtrar por monto.

            // Obtenemos solo los IDs de los clientes que cumplen la condición para la consulta final
            var clienteIds = await _context.Compras
                .Where(comp => comp.FechaCompra >= fechaInicio) // Filtro por último mes
                .GroupBy(comp => comp.ClienteId)
                .Select(g => new
                {
                    ClienteId = g.Key,
                    // *** CAMBIO AQUÍ: Convertir a double antes de sumar ***
                    MontoTotal = g.Sum(p => (double)p.MontoTotal)
                })
                .Where(r => r.MontoTotal >= (double)montoMinimo) // Monto de compras >= 5'000.000 COP
                .Select(x => x.ClienteId)
                .ToListAsync();

            // Consulta final para obtener los clientes completos con sus compras y tipo de documento
            return await _context.Clientes
                .Where(c => clienteIds.Contains(c.ClienteId))
                .Include(c => c.TipoDocumento)
                .Include(c => c.Compras.Where(comp => comp.FechaCompra >= fechaInicio)) // Solo compras del último mes
                .ToListAsync();
        }
    }
}
