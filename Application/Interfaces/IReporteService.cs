using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IReporteService
    {
        // Genera el archivo para la consulta individual (CSV/TXT)
        Task<byte[]> ExportarClienteAsync(Cliente cliente, ExportFormat format);

        // Genera el reporte de fidelización (Excel) [cite: 18]
        Task<byte[]> GenerarReporteFidelizacionAsync(List<Cliente> clientes);
    }

    // Enum para manejar el formato de exportación
    public enum ExportFormat
    {
        Csv,
        Excel,
        Txt
    }
}
