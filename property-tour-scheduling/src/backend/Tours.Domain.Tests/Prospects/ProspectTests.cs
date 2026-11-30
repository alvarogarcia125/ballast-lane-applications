using Tours.Domain.Helpers;
using Tours.Domain.Prospects;
using static Tours.Domain.Tests.TestData;

namespace Tours.Domain.Tests.Prospects;

public class ProspectTests
{
    [Fact]
    public void Create_NormalizesInput()
    {
        var prospect = new Prospect(1, " Pat Prospect ", " PAT@mail.com ", "  ", Now);

        Assert.Equal(1, prospect.AgentId);
        Assert.Equal("Pat Prospect", prospect.FullName);
        Assert.Equal("pat@mail.com", prospect.Email);
        Assert.Null(prospect.Phone);
        Assert.Equal(Now, prospect.CreatedAt);
    }

    [Fact]
    public void Create_InvalidEmail_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new Prospect(1, "Pat", "nope", null, Now));
        Assert.Equal(ProspectErrors.Invalid, ex.Code);
    }

    [Fact]
    public void UpdateContact_KeepsPhoneWhenBlank()
    {
        var prospect = new Prospect(1, "Pat", "pat@mail.com", "555-0100", Now);

        prospect.UpdateContact("Patricia", null);

        Assert.Equal("Patricia", prospect.FullName);
        Assert.Equal("555-0100", prospect.Phone);
    }
}
