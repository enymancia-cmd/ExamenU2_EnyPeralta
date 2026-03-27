/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenU2.Controllers
{
    public class EmpleadoController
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
    [Route("api/empleados")]
    public class EmpleadosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmpleadosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Empleados.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var emp = await _context.Empleados.FindAsync(id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Empleado e)
        {
            if (_context.Empleados.Any(x => x.Documento == e.Documento))
                return BadRequest("Documento duplicado");

            _context.Empleados.Add(e);
            await _context.SaveChangesAsync();
            return Ok(e);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Empleado e)
        {
            var emp = await _context.Empleados.FindAsync(id);
            if (emp == null) return NotFound();

            emp.Nombre = e.Nombre;
            emp.Apellido = e.Apellido;
            emp.Departamento = e.Departamento;
            emp.PuestoTrabajo = e.PuestoTrabajo;
            emp.SalarioBase = e.SalarioBase;

            await _context.SaveChangesAsync();
            return Ok(emp);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _context.Empleados.FindAsync(id);
            if (emp == null) return NotFound();

            emp.Activo = false;
            await _context.SaveChangesAsync();

            return Ok("Empleado desactivado");
        }

        [HttpGet("activos")]
        public async Task<IActionResult> Activos()
        {
            return Ok(await _context.Empleados.Where(e => e.Activo).ToListAsync());
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("SIIII FUNCIONA");
            /*http://localhost:5226/api/empleados/test*/
        }
    }
}