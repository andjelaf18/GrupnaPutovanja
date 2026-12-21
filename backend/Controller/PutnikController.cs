using Microsoft.AspNetCore.Mvc;
using Neo4JProjekat.Models;
using Neo4JProjekat.Services;

namespace Neo4JProjekat.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PutnikController(TravellRepository repository) : ControllerBase
{
    
    [HttpGet("SviPutnici")]
    public async Task<ActionResult<List<Putnik>>> SviPutnici() =>
        Ok(await repository.SviPutniciAsync());


    [HttpGet("PronadjiPutnika/{id}")]
    public async Task<ActionResult<Ponuda>> PronadjiPutnika(int id)
    {
        var pp = await repository.PronadjiPutnikaAsync(id);
        var p = pp.FirstOrDefault();

        if (p == null)
            return BadRequest("Putnik nije pronadjen.");

        return Ok(p);
    }


}