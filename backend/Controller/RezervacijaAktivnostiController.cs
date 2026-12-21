using Microsoft.AspNetCore.Mvc;
using Neo4JProjekat.Models;
using Neo4JProjekat.Services;

namespace Neo4JProjekat.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RezervacijaAktivnostiController(TravellRepository repository) : ControllerBase
{
    
    [HttpGet("SveRezervacijeAktivnosti")]
    public async Task<ActionResult<List<RezervacijaAktivnosti>>> SveRezervacijeAktivnosti() =>
        Ok(await repository.SveRezervacijeAktivnostiAsync());


    [HttpGet("PronadjiRezervacijuAktivnosti/{id}")]
    public async Task<ActionResult<RezervacijaAktivnosti>> PronadjiRezervacijuAktivnosti(int id)
    {
        var r = await repository.PronadjiRezervacijuAktivnostiAsync(id);
        var p = r.FirstOrDefault();

        if (p == null)
            return BadRequest("Rezervacija aktivnosti nije pronadjena.");

        return Ok(p);
    }



}