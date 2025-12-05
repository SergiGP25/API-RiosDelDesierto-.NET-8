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
        public string NumeroDocumento { get; set; } 
        public string Nombre { get; set; } 
        public string Apellido { get; set; } 
        public string Correo { get; set; } 
        public string Telefono { get; set; }

        public TipoDocumento TipoDocumento { get; set; }
        public ICollection<Compra> Compras { get; set; }
    }
}
