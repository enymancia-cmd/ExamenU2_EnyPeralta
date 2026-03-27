/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenU2.Controllers
{
    public class DetallePlanillaController
    {

    }
}*/

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanillaAPI.Data;
using PlanillaAPI.Models;

namespace PlanillaAPI.Controllers
{
    [ApiController]
    [Route("api/detallesplanilla")]
    public class DetallesPlanillaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DetallesPlanillaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("planilla/{planillaId}")]
        public async Task<IActionResult> GetByPlanilla(int planillaId)
        {
            return Ok(await _context.DetallesPlanilla
                .Where(d => d.PlanillaId == planillaId)
                .ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var d = await _context.DetallesPlanilla.FindAsync(id);
            if (d == null) return NotFound();
            return Ok(d);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DetallePlanilla d)
        {
            if (d.SalarioBase < 0 || d.Bonificaciones < 0 || d.Deducciones < 0)
                return BadRequest("Valores negativos no permitidos");

            d.SalarioNeto = d.SalarioBase + d.MontoHorasExtra + d.Bonificaciones - d.Deducciones;

            _context.DetallesPlanilla.Add(d);
            await _context.SaveChangesAsync();

            return Ok(d);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DetallePlanilla d)
        {
            var det = await _context.DetallesPlanilla.FindAsync(id);
            if (det == null) return NotFound();

            det.SalarioBase = d.SalarioBase;
            det.MontoHorasExtra = d.MontoHorasExtra;
            det.Bonificaciones = d.Bonificaciones;
            det.Deducciones = d.Deducciones;

            det.SalarioNeto = d.SalarioBase + d.MontoHorasExtra + d.Bonificaciones - d.Deducciones;

            await _context.SaveChangesAsync();
            return Ok(det);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var d = await _context.DetallesPlanilla.FindAsync(id);
            if (d == null) return NotFound();

            _context.DetallesPlanilla.Remove(d);
            await _context.SaveChangesAsync();

            return Ok("Eliminado");
        }

        [HttpGet("empleado/{empleadoId}")]
        public async Task<IActionResult> GetByEmpleado(int empleadoId)
        {
            return Ok(await _context.DetallesPlanilla
                .Where(d => d.EmpleadoId == empleadoId)
                .ToListAsync());
        }
    }
}