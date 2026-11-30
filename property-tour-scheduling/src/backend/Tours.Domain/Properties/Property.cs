namespace Tours.Domain.Properties;

/// <summary>A rental property that can be toured. Seeded reference data.</summary>
public class Property
{
    private Property()
    {
    }

    public Property(int id, string name, string address, bool isActive = true)
    {
        Id = id;
        Name = name;
        Address = address;
        IsActive = isActive;
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public bool IsActive { get; private set; }
}
