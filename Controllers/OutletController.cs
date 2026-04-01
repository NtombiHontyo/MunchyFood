using FastFoodApp.Models;
using FastFoodApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace FastFoodApp.Controllers;

[ApiController]
[Route("[controller]")]
public class OutletController : ControllerBase
{
    public OutletController()
    {
        
    }
    //Get All Action
    [HttpGet]
    public ActionResult<List<Outlet>> GetAll() =>
        OutletService.GetAll();

    //Get by Id Action
    [HttpGet("{id}")]
    public ActionResult<Outlet> Get(int id)
    {
        var outlet = OutletService.Get(id);
        if(outlet == null)
            return NotFound();
        
        return outlet;
    }

    //POST Action
    [HttpPost]
    public IActionResult Create(Outlet outlet)
    {
        OutletService.Add(outlet);
        return CreatedAtAction(nameof(Get), new {id = outlet.Id}, outlet);
    }

    //PUT Action
    [HttpPut("{id}")]
    public IActionResult Update(int id, Outlet outlet)
    {
        if (id!= outlet.Id)
            return BadRequest();

        var existingOutlet = OutletService.Get(id);
        if(existingOutlet is null)
            return NotFound();
        
        OutletService.Update(outlet);

        return NoContent();
    }

    //Delete Action
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var outlet = OutletService.Get(id);

        if(outlet is null)
            return NotFound();

        OutletService.Delete(id);

        return NoContent();
    }

}