using LibraryManagementAPI.BAL.Interface;
using LibraryManagementAPI.Entity.DTO;
using LibraryManagementAPI.Entity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBooksService _service;

        public BooksController(IBooksService service)
        {
            _service = service;
        }

        [HttpGet("GetAllBooks")]
        public ActionResult GetBooks([FromQuery] string name = "", string code = "")
        {
            var response = _service.GetList(name, code);

            if (response.SuccessStatus)
            {
                return Ok(new
                {
                    Success = true,
                    Books = response.Data
                });
            }
            else
            {
                return BadRequest(response.Message);
            }
        }

        [HttpPost("RegisterBooks")]
        public ActionResult SaveBooks([FromBody] BooksDTO category)
        {
            if (category == null)
            {
                return BadRequest("Please enter category data.");
            }
            else
            {
                var response = _service.Save(category);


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

        [HttpGet("DeleteBooks")]
        public ActionResult DeleteBooks(int id)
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

        [HttpGet("GetBooksById")]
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
