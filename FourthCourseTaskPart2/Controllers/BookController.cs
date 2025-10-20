using FourthCourseTaskPart2.Infrastructure.Services.Abstractions;
using FourthCourseTaskPart2.Models;
using FourthCourseTaskPart2.Models.Book;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FourthCourseTaskPart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("GetPublishedAfter2015")]
        public async Task<IActionResult> GetBooksPublishedAfter2015()
        {
            var result = await _bookService.GetBooksPublishedAfter2015Async();
            return Ok(result);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var result = _bookService.GetAll();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bookService.GetByIdAsync(id);
            if (result is null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] BookDto book)
        {
            try
            {
                await _bookService.AddAsync(book);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] BookUpdateDto book)
        {
            try
            {
                await _bookService.UpdateAsync(book);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Remove([FromBody] RemovedDto book)
        {
            try
            {
                await _bookService.RemoveAsync(book);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
