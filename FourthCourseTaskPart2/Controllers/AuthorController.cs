using FourthCourseTaskPart2.Infrastructure.Services.Abstractions;
using FourthCourseTaskPart2.Models;
using FourthCourseTaskPart2.Models.Author;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace FourthCourseTaskPart2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet(("GetWithBooks"))]
        public async Task<IActionResult> GetAuthorsWithBooks()
        {
            var result = await _authorService.GetAuthorsWithBooksAsync();
            return Ok(result);
        }

        [HttpGet(("GetByName"))]
        public async Task<IActionResult> GetAuthorByName(string name)
        {
            var result = await _authorService.GetAuthorByNameAsync(name);
            if (result is null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet(("GetAll"))]
        public IActionResult GetAll()
        {
            var result = _authorService.GetAll();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetAuthorById(int id)
        {

            var result = await _authorService.GetByIdAsync(id);
            if (result is null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] AuthorDto authorDto)
        {
            try
            {

                await _authorService.AddAsync(authorDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromBody] AuthorUpdateDto authorDto)
        {
            try
            {
                await _authorService.UpdateAsync(authorDto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Remove([FromBody] RemovedDto author)
        {
            try
            {
                await _authorService.RemoveAsync(author);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
    }
}
