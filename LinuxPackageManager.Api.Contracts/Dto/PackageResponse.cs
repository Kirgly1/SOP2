namespace LinuxPackageManager.Api.Contracts.Dto;

public record PackageResponse(
    long Id,
    string Name,
    string Version,
    string Architecture,
    string RepositoryName,
    DateTime  CreatedAt
    );