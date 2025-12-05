using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TipoDocumento
    {
        public int TipoDocumentoId { get; set; }
        public string Codigo { get; set; } // Ej: "CC", "NIT", "PASS"
        public string Descripcion { get; set; }

        // Navegación
        public ICollection<Cliente> Clientes { get; set; }
    }
}
