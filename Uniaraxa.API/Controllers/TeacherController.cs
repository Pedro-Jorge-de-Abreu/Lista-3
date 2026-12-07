using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Service.Services;

namespace Uniaraxa.API.Controllers
{
    [ApiController]
    [Route("/")]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherservice _teacherservice;

        public TeacherController(ITeacherservice teacherservice)
        {
            _teacherservice = teacherservice;
        }
        [HttpPost]
        [Route("Api/teacher")]
        public IActionResult AddTeacher([FromBody] Teacherservice teacher)
        {
            _teacherservice.AddTeacher(teacher);
            return Ok("Teacher cadastrado com sucesso");
        }

        [HttpGet]
        [Route("Api/teacher/{id}")]
        public IActionResult GetByIdT(int id)
        {
            var resultado = _teacherservice.GetTeacherById(id);

            if (resultado == null)
                return NotFound("Teacher não encontrado!");

            return Ok(resultado);

        }

        [HttpGet]
        [Route("Api/teacher")]
        public IActionResult GetByAllT()
        {
            var resultado = _teacherservice.GetAllTeachers();

            if (resultado == null)
                return NotFound("Nenhum Teacher encontrado!");

            return Ok(resultado);

        }

        [HttpDelete]
        [Route("Api/teacher")]
        public IActionResult DeleteT(int id)
        {
            _teacherservice.DeleteTeacher(id);
            return NoContent();

        }



        [HttpPut]
        [Route("Api/teacher")]
        public IActionResult UpdateTeacher([FromBody] Teacherservice teacher)
        {
            _teacherservice.UpdateTeacher(teacher);
            return Ok("Student atualizado com sucesso");
        }


    }
}
