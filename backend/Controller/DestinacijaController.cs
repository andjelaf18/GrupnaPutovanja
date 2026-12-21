using Microsoft.AspNetCore.Mvc;
using Neo4JProjekat.Models;
using Neo4JProjekat.Services;

namespace Neo4JProjekat.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DestinacijaController(TravellRepository repository) : ControllerBase
{
    
    [HttpGet("SveDestinacije")]
    public async Task<ActionResult<List<Destinacije>>> SveDestinacije() =>
        Ok(await repository.SveDestinacijeAsync());


    [HttpGet("PronadjiDestinaciju/{id}")]
    public async Task<ActionResult<Destinacije>> PronadjiDestinaciju(int id)
    {
        var destinacije = await repository.PronadjiDestinacijuAsync(id);
        var destinacija = destinacije.FirstOrDefault();

        if (destinacija == null)
            return BadRequest("Destinacija nije pronadjena.");

        return Ok(destinacija);
    }


}