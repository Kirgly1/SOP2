using LinuxPackageManager.Api.Contracts.Dto;
using LinuxPackageManager.Api.Contracts.EndPoints;
using LinuxPackageManager.Api.Contracts.Hateoas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;

namespace LinuxPackageManager.Application;

public class PackageResourceAssembler
{
    private readonly IUrlHelper _urlHelper;

    // Safe URL generation
    public PackageResourceAssembler(IUrlHelperFactory urlHelperFactory, IActionContextAccessor actionContextAccessor)
    {
        _urlHelper = urlHelperFactory.GetUrlHelper(actionContextAccessor.ActionContext);
    }

    public PackageResponse ToResource(PackageResponse package)
    {
        // self link on resource
        package.Links.Add(new LinkDto(
            _urlHelper.Action(nameof(IPackagesApi.GetPackageById), "Packages", new { id = package.Id }),
            "self",
            "GET"));
        
        // TODO: Another links for packet repository
        
        return package;
    }
}