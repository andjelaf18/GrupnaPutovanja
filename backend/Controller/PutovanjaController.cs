using Microsoft.AspNetCore.Mvc;
using Neo4JProjekat.Models;
using Neo4JProjekat.Services;

namespace Neo4JProjekat.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PutovanjeController(TravellRepository repository) : ControllerBase
{
    
    [HttpGet("SvaPutovanja")]
    public async Task<ActionResult<List<Putovanje>>> SvaPutovanja() =>
        Ok(await repository.SvaPutovanjaAsync());


    [HttpGet("PronadjiPutovanje/{id}")]
    public async Task<ActionResult<Putovanje>> PronadjiPutovanje(int id)
    {
        var pp = await repository.PronadjiPutovanjeAsync(id);
        var p = pp.FirstOrDefault();

        if (p == null)
            return BadRequest("Putovanje nije pronadjeno.");

        return Ok(p);
    }


}