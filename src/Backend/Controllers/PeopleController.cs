using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PeopleController(AppDbContext context) : ControllerBase
{
  [HttpGet]
  public async Task<IActionResult> GetPeople()
  {
    try
    {
      var people = await context.People.ToListAsync();
      return Ok(people);
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
    }
  }

  [HttpGet("{id:int}", Name = "GetPerson")]
  public async Task<IActionResult> GetPerson(int id)
  {
    try
    {
      var person = await context.People.FindAsync(id);

      if (person is null)
        return NotFound();

      return Ok(person);
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
    }
  }

  [HttpPost]
  public async Task<IActionResult> AddPerson(Person person)
  {
    try
    {
      context.People.Add(person);
      await context.SaveChangesAsync();
      return CreatedAtRoute("GetPerson", new { id = person.Id }, person);
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
    }
  }

  [HttpPut("{id:int}")]
  public async Task<IActionResult> UpdatePerson(int id, [FromBody] Person person)
  {
    try
    {
      if (id != person.Id)
        return BadRequest("Id mismatch");

      if (!await context.People.AnyAsync(p => p.Id == id))
        return NotFound();

      context.People.Update(person);
      await context.SaveChangesAsync();
      return NoContent();
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
    }
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> DeletePersion(int id)
  {
    try
    {
      var person = await context.People.FindAsync(id);
      if (person is null)
        return NotFound();

      context.Remove(person);
      await context.SaveChangesAsync();
      return NoContent();
    }
    catch (Exception ex)
    {
      return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
    }
  }
}
