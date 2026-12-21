using Microsoft.AspNetCore.Mvc;
using Neo4JProjekat.Models;
using Neo4JProjekat.Services;

namespace Neo4JProjekat.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RezervacijaPutovanjaController(TravellRepository repository) : ControllerBase
{
    
    [HttpGet("SveRezervacijePutovanja")]
    public async Task<ActionResult<List<RezervacijaPutovanja>>> SveRezervacijePutovanja() =>
        Ok(await repository.SveRezervacijePutovanjaAsync());


    [HttpGet("PronadjiRezervacijuPutovanja/{id}")]
    public async Task<ActionResult<RezervacijaPutovanja>> PronadjiRezervacijuPutovanja(int id)
    {
        var r = await repository.PronadjiRezervacijuPutovanjaAsync(id);
        var p = r.FirstOrDefault();

        if (p == null)
            return BadRequest("Rezervacija putovanja nije pronadjena.");

        return Ok(p);
    }


}