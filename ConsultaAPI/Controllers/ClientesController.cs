using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IReporteService _reporteService;

    public ClientesController(IClienteRepository clienteRepository, IReporteService reporteService)
    {
        // El IClienteRepository (y su implementación concreta ClienteRepository)
        // se inyecta gracias a la configuración en Program.cs
        _clienteRepository = clienteRepository;
        _reporteService = reporteService;
    }

    /// <summary>
    /// Desarrollar una API que consulte por número de documento la información del cliente.
    /// </summary>
    [HttpGet("{numeroDocumento}")]
    [ProducesResponseType(typeof(ClienteConsultaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetByDocumento(string numeroDocumento)
    {
        // 1. Consulta al Repositorio
        Cliente cliente = await _clienteRepository.GetByDocumentoAsync(numeroDocumento);

        if (cliente == null)
        {
            return NotFound($"Cliente con número de documento {numeroDocumento} no encontrado.");
        }

        // 2. Mapeo de Entidad (Domain) a DTO (Application)
        // Usamos DTOs para evitar exponer directamente la Entidad del dominio
        var clienteDto = new ClienteConsultaDto
        {
            TipoDocumento = cliente.TipoDocumento?.Codigo ?? "N/A",
            NumeroDocumento = cliente.NumeroDocumento,
            Nombre = cliente.Nombre,
            Apellido = cliente.Apellido,
            Correo = cliente.Correo,
            Telefono = cliente.Telefono,
            Compras = cliente.Compras
                .Select(c => new CompraDto
                {
                    FechaCompra = c.FechaCompra,
                    Monto = c.MontoTotal,
                    Descripcion = c.Descripcion
                })
                .ToList()
        };

        // 3. Respuesta a la API
        return Ok(clienteDto); // El resultado de la consulta se debe mostrar en pantalla 
    }

    [HttpGet("export/{numeroDocumento}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ExportarCliente(string numeroDocumento, [FromQuery] string formato = "csv")
    {
        // 1. Obtener la información completa del cliente (misma consulta que antes)
        Cliente cliente = await _clienteRepository.GetByDocumentoAsync(numeroDocumento);

        if (cliente == null)
        {
            return NotFound($"Cliente con número de documento {numeroDocumento} no encontrado para exportar.");
        }

        // 2. Determinar el formato solicitado
        if (!Enum.TryParse(formato, true, out ExportFormat exportFormat))
        {
            exportFormat = ExportFormat.Csv; // Por defecto, CSV
        }

        // 3. Generar el archivo binario usando el ReporteService
        var fileBytes = await _reporteService.ExportarClienteAsync(cliente, exportFormat);

        // 4. Devolver el archivo con el tipo de contenido y nombre adecuados
        string fileName = $"Cliente_{numeroDocumento}_{DateTime.Now:yyyyMMdd}.csv";
        string contentType = "text/csv";

       
        return File(fileBytes, contentType, fileName);
    }
    /// <summary>
    /// Genera el reporte de fidelización en formato Excel.
    /// Clientes con compras superiores a 5'000.000 COP en el último mes.
    /// </summary>
    [HttpGet("reporte-fidelizacion")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> GenerarReporteFidelizacion()
    {
        var montoMinimo = 5000000;// 5'000.000 de pesos COP [cite: 18]
        var fechaInicio = DateTime.Now.AddMonths(-1);

        // 1. Obtener la lista de clientes fidelizables (usando el repositorio)
        var clientesFidelizables = await _clienteRepository.GetClientesFidelizablesAsync(fechaInicio, montoMinimo);

        if (clientesFidelizables == null || !clientesFidelizables.Any())
        {
            // Se debe tener al menos un cliente en el Seed Data que cumpla
            return NotFound("No se encontraron clientes que cumplan las condiciones de fidelización (> 5M COP en el último mes).");
        }

        // 2. Generar el archivo Excel binario (usando el ReporteService)
        var fileBytes = await _reporteService.GenerarReporteFidelizacionAsync(clientesFidelizables);

        // 3. Devolver el archivo
        string fileName = $"ReporteFidelizacion_{DateTime.Now:yyyyMMdd}.xlsx";
        string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"; // MIME type para Excel

        return File(fileBytes, contentType, fileName);
    }
}