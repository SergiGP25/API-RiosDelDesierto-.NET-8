using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Compra
    {
        public int CompraId { get; set; }
        public int ClienteId { get; set; }
        public DateTime FechaCompra { get; set; }
        public decimal MontoTotal { get; set; } // Necesario para el reporte de fidelización 
        public string Descripcion { get; set; } // Opcional, campo que considere necesario 

        // Navegación (para acceder al cliente)
        public Cliente Cliente { get; set; }
    }
}
