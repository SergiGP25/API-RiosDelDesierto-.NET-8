using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IClienteRepository
    {
        // Requerimiento de la API: Consultar por número de documento [cite: 10]
        Task<Cliente> GetByDocumentoAsync(string numeroDocumento);

        // Requerimiento de Fidelización: Obtener clientes que cumplan la condición [cite: 18]
        Task<List<Cliente>> GetClientesFidelizablesAsync(DateTime fechaInicio, decimal montoMinimo);
    }
}
