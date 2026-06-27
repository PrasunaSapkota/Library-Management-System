using LibraryManagementAPI.BAL.Interface;
using LibraryManagementAPI.Entity.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentsService _service;

        public StudentsController(IStudentsService service)
        {
            _service = service;
        }

        [HttpGet("GetAllStudents")]
        public ActionResult GetStudents([FromQuery] string name = "", string code = "")
        {
            var response = _service.GetList(name, code);

            if (response.SuccessStatus)
            {
                return Ok(new
                {
                    Success = true,
                    Status = response.Data
                });
            }
            else
            {
                return BadRequest(response.Message);
            }
        }

        [HttpPost("RegisterStudents")]
        public ActionResult SaveStudents([FromBody] StudentsDTO status)
        {
            if (status == null)
            {
                return BadRequest("Please enter Students data.");
            }
            else
            {
                var response = _service.Save(status);

                if (response.SuccessStatus == true)
                {
                    return Ok(response.Message);
                }
                else
                {
                    return BadRequest(response.Message);
                }
            }
        }

        [HttpGet("DeleteStudents")]
        public ActionResult DeleteStudents(int id)
        {
            var response = _service.Delete(id);

            if (response.SuccessStatus)
            {
                return Ok(response.Message);
            }
            else
            {
                return BadRequest(response.Message);
            }
        }

        [HttpGet("GetStudentsById")]
        public ActionResult GetById(int id)
        {
            var response = _service.GetById(id);

            if (response.SuccessStatus)
            {
                return Ok(response.Data);
            }
            else
            {
                return BadRequest(response.Message);
            }
        }
    }
}
