using LinuxPackageManager.Api.Contracts.Dto;
using LinuxPackageManager.Api.Contracts.EndPoints;
using LinuxPackageManager.Application;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace LinuxPackageManager.Host.Controllers;

[ApiController]
[Route("/api/packages")]
[Produces(MediaTypeNames.Application.Json)]
public class PackagesController : ControllerBase, IPackagesApi
{
    private readonly IPackageService _packageService;
    private readonly PackageResourceAssembler _assembler;

    public PackagesController(IPackageService packageService, PackageResourceAssembler assembler)
    {
        _packageService = packageService;
        _assembler = assembler;
    }
    
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetPackageById([FromRoute] long id)
    {
        var package = await _packageService.GetByIdAsync(id);

        if (package is null)
        {
            return NotFound(new StatusResponse("error", $"Пакет с ID {id} не найден"));
        }
        
        var resource = _assembler.ToResource(package);
        
        return Ok(resource);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePackage([FromBody] CreatePackageRequest request)
    {
        var newPackage = await _packageService.CreateAsync(request);
        
        // Тоже добавляем ссылки к созданному объекту
        var resource = _assembler.ToResource(newPackage);
        
        // CreatedAtAction теперь использует ссылку из самого ресурса
        return CreatedAtAction(nameof(GetPackageById), new { id = newPackage.Id }, resource);
    }
    
}