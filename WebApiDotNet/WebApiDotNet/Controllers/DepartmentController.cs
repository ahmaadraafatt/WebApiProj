using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiDotNet.DTO;
using WebApiDotNet.Models;

namespace WebApiDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        ITIContext Context;
        public DepartmentController(ITIContext _context)
        {
            Context = _context;
        }
        [HttpGet("Count")]
        [Authorize]
        public IActionResult GetDeptDetails()
        {
            List<Department> DeptList = Context.Department.Include(d => d.Emps).ToList();
            List<DeptWithEmpCountDTO> deptListDTO =
                new List<DeptWithEmpCountDTO>();
            foreach (Department item in DeptList)
            {
                DeptWithEmpCountDTO deptDTO = new DeptWithEmpCountDTO();
                deptDTO.Id = item.Id;
                deptDTO.Name = item.Name;
                deptDTO.EmpCount = item.Emps.Count();
                deptListDTO.Add(deptDTO);
            }
            return Ok(deptListDTO);
        }

        //api/Department -> get
        [HttpGet]
        public IActionResult DisplayAllDept()
        {
            List<Department> DeptList = Context.Department.ToList();
            return Ok(DeptList);
        }
        [HttpGet]
        [Route("{id:int}")] //api/department/1
        public IActionResult GetById(int id)
        {
            Department dept = Context.Department.FirstOrDefault(d => d.Id == id);
            return Ok(dept);
        }

        [HttpGet("{name:alpha}")]
        public IActionResult GetByName(string name)
        {
            Department dept = Context.Department.FirstOrDefault(n => n.Name == name);
            return Ok(dept);
        }

        //api/Department -> post
        [HttpPost]
        [Authorize]
        public IActionResult AddDept(Department dept)
        {
            Context.Department.Add(dept);
            Context.SaveChanges();
            //return Created($"http://localhost:7104/api/Department/{dept.Id}", dept);
            return CreatedAtAction("GetById", dept);
        }

        //api/Department -> put

        [HttpPut("{id}")]
        [Authorize]
        public IActionResult UpdateDept(int id, Department departfromRequest)
        {
            Department departfromDB = Context.Department.FirstOrDefault(d => d.Id == id);
            if (departfromDB != null)
            {
                departfromDB.Name = departfromRequest.Name;
                departfromDB.ManagerName = departfromRequest.ManagerName;
                Context.SaveChanges();
                return NoContent();
            }
            else
            {
                return NotFound("Department Not Found");
            }
        }
    }
}