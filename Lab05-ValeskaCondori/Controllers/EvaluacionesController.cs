using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab05_ValeskaCondori.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EvaluacionesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public EvaluacionesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() 
        => Ok(await _unitOfWork.Repository<Evaluacione>().GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var eval = await _unitOfWork.Repository<Evaluacione>().GetByIdAsync(id);
        if (eval == null) return NotFound();
        return Ok(eval);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Evaluacione eval)
    {
        await _unitOfWork.Repository<Evaluacione>().AddAsync(eval);
        await _unitOfWork.Complete();
        return CreatedAtAction(nameof(Get), new { id = eval.IdEvaluacion }, eval);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Evaluacione eval)
    {
        if (id != eval.IdEvaluacion) return BadRequest();

        _unitOfWork.Repository<Evaluacione>().Update(eval);
        await _unitOfWork.Complete();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eval = await _unitOfWork.Repository<Evaluacione>().GetByIdAsync(id);
        if (eval == null) return NotFound();

        _unitOfWork.Repository<Evaluacione>().Delete(eval);
        await _unitOfWork.Complete();
        return NoContent();
    }
}