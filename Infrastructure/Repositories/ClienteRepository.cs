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
            _context = context;
        }

        public async Task<Cliente> GetByDocumentoAsync(int tipoDocumentoId, string numeroDocumento)
        {
            // Usamos EF Core para buscar el cliente por TipoDocumentoId Y NumeroDocumento
            return await _context.Clientes
                                  .Include(c => c.TipoDocumento) // Incluye el tipo de documento
                                  .Include(c => c.Compras)        // Incluye el historial de compras
                                  .FirstOrDefaultAsync(c =>
                                      c.TipoDocumentoId == tipoDocumentoId &&
                                      c.NumeroDocumento == numeroDocumento);
        }

        public async Task<List<Cliente>> GetClientesFidelizablesAsync(DateTime fechaInicio, decimal montoMinimo)
        {
            // Usamos LINQ en EF Core para agrupar las compras por cliente y sumar el monto
            // dentro del periodo de tiempo especificado y filtrar por monto.

            // Obtenemos solo los IDs de los clientes que cumplen la condición para la consulta final
            var clienteIds = await _context.Compras
                .Where(comp => comp.FechaCompra >= fechaInicio)
                .GroupBy(comp => comp.ClienteId)
                .Select(g => new
                {
                    ClienteId = g.Key,
                    MontoTotal = g.Sum(p => (double)p.MontoTotal)
                })
                .Where(r => r.MontoTotal >= (double)montoMinimo) // Monto de compras >= 5'000.000 COP
                .Select(x => x.ClienteId)
                .ToListAsync();

            return await _context.Clientes
                .Where(c => clienteIds.Contains(c.ClienteId))
                .Include(c => c.TipoDocumento)
                .Include(c => c.Compras.Where(comp => comp.FechaCompra >= fechaInicio))
                .ToListAsync();
        }
    }
}
