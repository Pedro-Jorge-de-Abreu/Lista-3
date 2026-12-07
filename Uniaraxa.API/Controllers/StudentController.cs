using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers
{
    [ApiController]
    [Route("/")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentservice _studentservice;

        public StudentController(IStudentservice studentservice)
        {
            _studentservice = studentservice;
        }

        [HttpPost]
        [Route("Api/student")]
        public IActionResult AddStudent([FromBody] Student student)
        {
            _studentservice.AddStudent(student);
            return Ok("Student cadastrado com sucesso");
        }

        [HttpGet]
        [Route("Api/student/{id}")]
        public IActionResult GetById(int id) {
            var resultado= _studentservice.GetStudentById(id);

            if(resultado==null) 
                return NotFound("Student não encontrado!");
            
            return Ok(resultado);

        }

        [HttpGet]
        [Route("Api/student")]
        public IActionResult GetByAll()
        {
            var resultado = _studentservice.GetAllStudents();

            if (resultado == null)
                return NotFound("Nenhum student encontrado!");

            return Ok(resultado);

        }

        [HttpDelete]
        [Route("Api/student")]
        public IActionResult Delete(int id)
        {
            _studentservice.DeleteStudent(id);
            return NoContent();

        }



        [HttpPut]
        [Route("Api/student")]
        public IActionResult UpdateStudent([FromBody] Student student)
        {
            _studentservice.UpdateStudent(student);
            return Ok("Student atualizado com sucesso");
        }
    }
}
