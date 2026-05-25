using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppMaestroDetalle
{
    public class Mantenimiento
    {
        public int Id { get; set; }
        public int VehiculoId { get; set; }
        public string Fecha { get; set; }
        public string Tipo { get; set; }
        public double Costo { get; set; }
    }
}
