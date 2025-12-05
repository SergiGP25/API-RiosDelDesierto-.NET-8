using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Repositories;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IReporteService _reporteService;
    private readonly ITipoDocumentoRepository _tipoDocumentoRepository;

    public ClientesController(IClienteRepository clienteRepository, IReporteService reporteService, ITipoDocumentoRepository tipoDocumentoRepository)
    {
       
        _clienteRepository = clienteRepository;
        _reporteService = reporteService;
        _tipoDocumentoRepository = tipoDocumentoRepository;
    }

    /// <summary>
    /// Consulta informacion del cliente por numero de documento.
    /// </summary>
    [HttpGet("{tipoDocumento}/{numeroDocumento}")]
    [ProducesResponseType(typeof(ClienteConsultaDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetByDocumento(int tipoDocumento, string numeroDocumento)
    {
        // 1. Consulta al Repositorio
        Cliente cliente = await _clienteRepository.GetByDocumentoAsync(tipoDocumento, numeroDocumento);
        if (cliente == null)
        {
            return NotFound($"Cliente con número de documento {numeroDocumento} no encontrado.");
        }
        // Mapeo del DTO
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
        return Ok(clienteDto); // El resultado de la consulta
    }
    /// <summary>
    /// Generera un archivo exportable con la información del cliente.
    /// </summary>
    [HttpGet("Reporte/{tipoDocumento}/{numeroDocumento}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> ExportarCliente(int tipoDocumento,string numeroDocumento, [FromQuery] string formato = "csv")
    {
      
        Cliente cliente = await _clienteRepository.GetByDocumentoAsync(tipoDocumento ,numeroDocumento);
        if (cliente == null)
        {
            return NotFound($"Cliente con número de documento {numeroDocumento} no encontrado para exportar.");
        }

        //Determinar el formato solicitado
        if (!Enum.TryParse(formato, true, out ExportFormat exportFormat))
        {
            exportFormat = ExportFormat.Csv;
        }

        // Generar el archivo binario usando el ReporteService
        var fileBytes = await _reporteService.ExportarClienteAsync(cliente, exportFormat);

        // Devolver el archivo con el tipo de contenido y nombre adecuados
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
        var montoMinimo = 5000000;
        var fechaInicio = DateTime.Now.AddMonths(-1);

        // Obtener la lista de clientes fidelizables
        var clientesFidelizables = await _clienteRepository.GetClientesFidelizablesAsync(fechaInicio, montoMinimo);

        if (clientesFidelizables == null || !clientesFidelizables.Any())
        {
            return NotFound("No se encontraron clientes que cumplan las condiciones de fidelización (> 5M COP en el último mes).");
        }

        // Generar el archivo Excel binario
        var fileBytes = await _reporteService.GenerarReporteFidelizacionAsync(clientesFidelizables);

        // Devolver el archivo
        string fileName = $"ReporteFidelizacion_{DateTime.Now:yyyyMMdd}.xlsx";
        string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        return File(fileBytes, contentType, fileName);
    }
    [HttpGet("Documentos")]
    [ProducesResponseType(typeof(TipoDocumentoDto), 200)]
    public async Task<ActionResult<IEnumerable<TipoDocumento>>> GetTiposDocumento()
    {
        var tipos = await _tipoDocumentoRepository.GetAllAsync();
        var documentosDto = tipos.Select(t => new TipoDocumentoDto
        {
            Id = t.TipoDocumentoId, 
            Documento = t.Codigo,
            Descripcion = t.Descripcion
        }).ToList();
        return Ok(documentosDto);
    }
}