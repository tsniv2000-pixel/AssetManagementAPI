using Microsoft.AspNetCore.Mvc;
using AssetManagementAPI.Models;

[ApiController]
[Route("api/[controller]")]
public class AssetController : ControllerBase
{
    private readonly IAssetService _service;

    public AssetController(IAssetService service)
    {
        _service = service;
    }

    // Get assets
    [HttpGet]
    public IActionResult GetAssets()
    {
        return Ok(_service.GetAll());
    }

    // Create asset
    [HttpPost]
    public IActionResult Create(AssetMaster asset)
    {
        return Ok(_service.Add(asset));
    }
}