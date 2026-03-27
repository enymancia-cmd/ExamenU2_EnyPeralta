/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenU2.Empleados
{
    public class DetallePlanilla
    {

    }
}*/
namespace PlanillaAPI.Models
{
    public class DetallePlanilla
    {
        public int Id { get; set; }

        public int PlanillaId { get; set; }
        public int EmpleadoId { get; set; }

        public decimal SalarioBase { get; set; }
        public decimal MontoHorasExtra { get; set; }
        public decimal Bonificaciones { get; set; }
        public decimal Deducciones { get; set; }
        public decimal SalarioNeto { get; set; }
    }
}