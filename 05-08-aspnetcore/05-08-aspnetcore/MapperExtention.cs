using CarService.DAL.Entities;

namespace _05_08_aspnetcore;

public record ServiceCategoryDto(int Id, string Name, string? Description);
public record SaveServiceCategoryDto(string Name, string? Description);
public record ServiceDto(int Id, int ServiceCategoryId, string Code, string Name, decimal Price, decimal NormHours);
public record SaveServiceDto(int ServiceCategoryId, string Code, string Name, decimal Price, decimal NormHours);
public static class MapperExtention
{
    public static ServiceCategoryDto ToDto(this ServiceCategory serviceCategory) =>
        new(serviceCategory.Id, serviceCategory.Name, serviceCategory.Description);
    public static ServiceDto ToDto(this Service service) =>
       new(service.Id, service.ServiceCategoryId, service.Code, service.Name, service.Price, service.NormHours);
}
