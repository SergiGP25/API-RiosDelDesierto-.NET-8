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
        public decimal MontoTotal { get; set; } 
        public string Descripcion { get; set; }
        public Cliente Cliente { get; set; }
    }
}
