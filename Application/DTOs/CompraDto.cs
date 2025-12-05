using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CompraDto
    {
        public DateTime FechaCompra { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
    }
}
