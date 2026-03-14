using Microsoft.AspNetCore.Mvc;
using AssetManagementAPI.Models;


[ApiController]
[Route("api/[controller]")]
public class VendorController : ControllerBase
{
    private readonly IVendorService _service;

    public VendorController(IVendorService service)
    {
        _service = service;
    }

    // Get all vendors
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    // Create vendor
    [HttpPost]
    public IActionResult Create(Vendor vendor)
    {
        return Ok(_service.Add(vendor));
    }

    // Update vendor
    [HttpPut("{id}")]
    public IActionResult Update(int id, Vendor vendor)
    {
        return Ok(_service.Update(id, vendor));
    }

    // Delete vendor
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(_service.Delete(id));
    }
}