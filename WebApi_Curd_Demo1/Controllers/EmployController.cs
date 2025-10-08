using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi_Curd_Demo1.Models;
using WebApi_Curd_Demo1.Repository;

namespace WebApi_Curd_Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployController : ControllerBase
    {
        private readonly IEmployRepository repo;
        public EmployController(IEmployRepository _repo)
        {
            repo = _repo;
        }


        [HttpGet]
        public IActionResult Get()
        {
            return Ok(repo.GetAll());
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var emp = repo.GetById(id);
            if(emp == null)
            {
                return NotFound();
            }
            return Ok(emp);
        }

        [HttpPost]
        public IActionResult Create(Employ employ)
        {
            repo.Add(employ);
            return Created();
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Employ employ)
        {
            if(id!=employ.Id)
            {
                return BadRequest();
            }
            repo.Update(employ);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            repo.Delete(id);
            return NoContent();
        }
        [HttpHead]
        public IActionResult Head()
        {
            var count = repo.GetAll().Count();
            Response.Headers.Add("Total Employ Count",count.ToString());
            return Ok();
        }

        [HttpOptions]
        public IActionResult Options()
        {
            Response.Headers.Add("Allow", "GET, POST, PATCH, DELETE, HEAD, OPTION");
            return Ok();
        }
        
    }
}
