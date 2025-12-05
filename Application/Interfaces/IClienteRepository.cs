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
        // Consultar por número de documento 
        Task<Cliente> GetByDocumentoAsync(int tipoDocumentoId, string numeroDocumento);

        // Obtener clientes que cumplan la condición de 5'000.000 millones
        Task<List<Cliente>> GetClientesFidelizablesAsync(DateTime fechaInicio, decimal montoMinimo);
    }
}
