using Contracts;
using Database;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
namespace Controllers;

[ApiController]
[Route("[controller]")]
public class TaskController : ControllerBase
{
   private readonly ITask _services;

   public TaskController(ITask services)
   {
      _services = services;
   }

   [HttpGet]
   public async Task<IActionResult> GetList()
   {
      return Ok(await _services.GetAsync());
   }

   [HttpPost]
   public async Task<IActionResult> AddTask(TodoTaskInsertRequest request)
   {
      var result = await _services.AddAsync(request);

      if (!result.IsSuccess)
         return BadRequest(result.Error);

      return Ok(result.Value);
   }


   [HttpPut]
   public async Task<IActionResult> UpdateTask(TodoTaskPutRequest request)
   {
      var result = await _services.UpdateAsync(request);
      if (!result.IsSuccess)
         return BadRequest(result.Error);

      return Ok(result.Value);
   }

   [HttpDelete("{id:guid}")]
   public async Task<IActionResult> DeleteTask(Guid id)
   {
      var result = await _services.RemoveAsync(id);

      if (!result.IsSuccess)
         return BadRequest(result.Error);

      return Ok(result.Value);
   }

}