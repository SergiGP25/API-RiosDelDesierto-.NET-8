using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class ClienteConsultaDto
    {
        // Datos básicos del cliente [cite: 5]
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }

       // Compras asociadas al cliente [cite: 5]
        public List<CompraDto> Compras { get; set; } = new List<CompraDto>();
    }
}
