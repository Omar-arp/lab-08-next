using Lab08_PaulDelgado.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab08_PaulDelgado.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LinqController : ControllerBase
{
    private readonly ILinqRepository _repo;

    public LinqController(ILinqRepository repo)
    {
        _repo = repo;
    }

    [HttpGet("ej1")] public async Task<IActionResult> Ej1() => Ok(await _repo.Ej1());
    [HttpGet("ej2")] public async Task<IActionResult> Ej2() => Ok(await _repo.Ej2());
    [HttpGet("ej3/{id}")] public async Task<IActionResult> Ej3(int id) => Ok(await _repo.Ej3(id));
    [HttpGet("ej4/{id}")] public async Task<IActionResult> Ej4(int id) => Ok(await _repo.Ej4(id));
    [HttpGet("ej5")] public async Task<IActionResult> Ej5() => Ok(await _repo.Ej5());
    [HttpGet("ej6")] public async Task<IActionResult> Ej6() => Ok(await _repo.Ej6());
    [HttpGet("ej7")] public async Task<IActionResult> Ej7() => Ok(await _repo.Ej7());
    [HttpGet("ej8")] public async Task<IActionResult> Ej8() => Ok(await _repo.Ej8());
    [HttpGet("ej9")] public async Task<IActionResult> Ej9() => Ok(await _repo.Ej9());
    [HttpGet("ej10")] public async Task<IActionResult> Ej10() => Ok(await _repo.Ej10());
    [HttpGet("ej11")] public async Task<IActionResult> Ej11() => Ok(await _repo.Ej11());
    [HttpGet("ej12")] public async Task<IActionResult> Ej12() => Ok(await _repo.Ej12());
}