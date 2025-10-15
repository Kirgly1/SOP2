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

    public PackageResourceAssembler(IUrlHelperFactory urlHelperFactory, IActionContextAccessor actionContextAccessor)
    {
        _urlHelper = urlHelperFactory.GetUrlHelper(actionContextAccessor.ActionContext);
    }

    public PackageResponse ToResource(PackageResponse package)
    {
        // Добавляем ссылку "self" - на сам этот ресурс
        package.Links.Add(new LinkDto(
            _urlHelper.Action(nameof(IPackagesApi.GetPackageById), "Packages", new { id = package.Id }),
            "self",
            "GET"));
        
        return package;
    }

    public CollectionResource<PackageResponse> ToCollectionResource(PagedList<PackageResponse> pagedList, string routeName)
    {
        var resourceItems = pagedList.Items.Select(ToResource).ToList();
        
        var collectionResource = new CollectionResource<PackageResponse>(resourceItems);
        
        collectionResource.Links.Add(new LinkDto(
            _urlHelper.RouteUrl(routeName, new { pageNumber = pagedList.PageNumber, pageSize = pagedList.PageSize }),
            "self", "GET"));

        if (pagedList.HasNextPage)
        {
            collectionResource.Links.Add(new LinkDto(
                _urlHelper.RouteUrl(routeName, new { pageNumber = pagedList.PageNumber + 1, pageSize = pagedList.PageSize }),
                "next", "GET"));
        }
        
        if (pagedList.HasPreviousPage)
        {
            collectionResource.Links.Add(new LinkDto(
                _urlHelper.RouteUrl(routeName, new { pageNumber = pagedList.PageNumber - 1, pageSize = pagedList.PageSize }),
                "prev", "GET"));
        }
        return collectionResource;
    }
}