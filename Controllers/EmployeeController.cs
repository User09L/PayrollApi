using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayrollApi.Models;
using PayrollApi.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace PayrollApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeesController(AppDbContext context) => _context = context;

        // GET: api/employees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees() =>
            await _context.Employees.ToListAsync();

        // GET: api/employees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            return emp == null ? NotFound() : emp;
        }

        // POST: api/employees
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee emp)
        {
            // Generate the Employee Number
            emp.EmployeeNumber = GenerateEmployeeNumber(emp.LastName, emp.DateOfBirth);

            _context.Employees.Add(emp);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetEmployee), new { id = emp.UniqueNumber }, emp);
        }


        // --------- Add this private function ---------
        private static string GenerateEmployeeNumber(string lastName, DateTime dob)
        {
            var prefix = lastName.Length >= 3 ? lastName.Substring(0, 3).ToUpper()
                                              : lastName.PadRight(3, 'X').ToUpper();

            var randomNumber = new Random().Next(0, 99999).ToString("D5");

            var dobPart = dob.ToString("ddMMMyyyy").ToUpper();

            return $"{prefix}-{randomNumber}-{dobPart}";
        }

        // PUT: api/employees/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, Employee emp)
        {
            if (id != emp.UniqueNumber)
                return BadRequest();

            _context.Entry(emp).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Employees.Any(e => e.UniqueNumber == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/employees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp == null) return NotFound();

            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
