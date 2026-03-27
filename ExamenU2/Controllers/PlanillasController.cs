/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenU2.Controllers
{
    public class PlanillaController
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
    [Route("api/planillas")]
    public class PlanillasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PlanillasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Planillas.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _context.Planillas.FindAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Planilla p)
        {
            if (_context.Planillas.Any(x => x.Periodo == p.Periodo))
                return BadRequest("Periodo ya existe");

            p.FechaCreacion = DateTime.Now;

            _context.Planillas.Add(p);
            await _context.SaveChangesAsync();

            return Ok(p);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Planilla p)
        {
            var planilla = await _context.Planillas.FindAsync(id);
            if (planilla == null) return NotFound();

            planilla.Periodo = p.Periodo;
            planilla.FechaPago = p.FechaPago;

            await _context.SaveChangesAsync();
            return Ok(planilla);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.Planillas.FindAsync(id);
            if (p == null) return NotFound();

            if (p.Estado == "Pagada")
                return BadRequest("No se puede eliminar");

            _context.Planillas.Remove(p);
            await _context.SaveChangesAsync();

            return Ok("Eliminada");
        }

        [HttpGet("periodo/{periodo}")]
        public async Task<IActionResult> GetPeriodo(string periodo)
        {
            return Ok(await _context.Planillas.Where(x => x.Periodo == periodo).ToListAsync());
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            var p = await _context.Planillas.FindAsync(id);
            if (p == null) return NotFound();

            p.Estado = estado;
            await _context.SaveChangesAsync();

            return Ok(p);
        }

        [HttpPost("generar")]
        public async Task<IActionResult> Generar()
        {
            string periodo = DateTime.Now.ToString("MMMM yyyy");

            if (_context.Planillas.Any(x => x.Periodo == periodo))
                return BadRequest("Ya existe planilla");

            var planilla = new Planilla
            {
                Periodo = periodo,
                FechaCreacion = DateTime.Now,
                Estado = "Pendiente"
            };

            _context.Planillas.Add(planilla);
            await _context.SaveChangesAsync();

            var empleados = _context.Empleados.Where(e => e.Activo).ToList();

            foreach (var emp in empleados)
            {
                var detalle = new DetallePlanilla
                {
                    PlanillaId = planilla.Id,
                    EmpleadoId = emp.Id,
                    SalarioBase = emp.SalarioBase,
                    SalarioNeto = emp.SalarioBase
                };

                _context.DetallesPlanilla.Add(detalle);
            }

            await _context.SaveChangesAsync();

            return Ok(planilla);
        }
    }
}