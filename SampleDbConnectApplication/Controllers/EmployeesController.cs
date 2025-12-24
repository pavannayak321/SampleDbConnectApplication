using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SampleDbConnectApplication.Data;
using SampleDbConnectApplication.Models;

namespace SampleDbConnectApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeDbContext _employeeDbContext;
        public EmployeesController(EmployeeDbContext employeeDbContext)
        {
                _employeeDbContext = employeeDbContext;
        }
        [HttpGet("totalEmployees")]
        public IEnumerable<Employee> GetEmployees()
        {
            return _employeeDbContext.Employees.ToList();
        }
    }
}
