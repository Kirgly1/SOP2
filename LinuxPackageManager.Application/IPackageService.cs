using LinuxPackageManager.Api.Contracts.Dto;

namespace LinuxPackageManager.Application;

public interface IPackageService
{
    Task<PackageResponse?>GetByIdAsync(long id);
    
    Task<PackageResponse?> CreateAsync(CreatePackageRequest request);
}