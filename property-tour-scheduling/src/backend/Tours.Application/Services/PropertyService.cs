using Tours.Application.Interfaces;
using Tours.Application.DTOs;

namespace Tours.Application.Services;

public sealed class PropertyService(IPropertyRepository properties)
{
    public async Task<IReadOnlyList<PropertyDto>> ListActiveAsync(CancellationToken ct)
    {
        var list = await properties.ListActiveAsync(ct);
        return list.Select(p => new PropertyDto(p.Id, p.Name, p.Address)).ToList();
    }
}
