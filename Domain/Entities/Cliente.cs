using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public int TipoDocumentoId { get; set; }
        public string NumeroDocumento { get; set; } // Campo de búsqueda [cite: 8, 10, 12]
        public string Nombre { get; set; } // [cite: 5, 13]
        public string Apellido { get; set; } // [cite: 5, 14]
        public string Correo { get; set; } // [cite: 5, 15]
        public string Telefono { get; set; } // [cite: 5, 16]

        // Navegación (para acceder a las compras)
        public TipoDocumento TipoDocumento { get; set; }
        public ICollection<Compra> Compras { get; set; } // Modelo con compras asociadas 
    }
}
