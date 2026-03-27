/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenU2.Empleados
{
    public class Planilla
    {

    }
}*/
namespace PlanillaAPI.Models
{
    public class Planilla
    {
        public int Id { get; set; }
        public string Periodo { get; set; } = "";
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaPago { get; set; }
        public string Estado { get; set; } = "Pendiente";
    }
}