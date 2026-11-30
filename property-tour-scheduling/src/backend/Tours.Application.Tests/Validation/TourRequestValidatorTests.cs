using Tours.Application.DTOs;
using Tours.Application.Validation;
using Tours.Domain.Tours;

namespace Tours.Application.Tests.Validation;

public class TourRequestValidatorTests
{
    private readonly TourRequestValidator _sut = new();

    private static TourRequest Valid() => new()
    {
        PropertyId = 1,
        ProspectName = "Pat",
        ProspectEmail = "pat@mail.com",
        ScheduledAt = DateTimeOffset.UtcNow.AddDays(1),
    };

    [Fact]
    public void ValidRequest_Passes()
    {
        Assert.True(_sut.Validate(Valid()).IsValid);
    }

    [Fact]
    public void EmptyRequest_ReportsEveryRequiredField()
    {
        var result = _sut.Validate(new TourRequest());

        Assert.Equivalent(
            new[] { "PropertyId", "ProspectName", "ProspectEmail", "ScheduledAt" },
            result.Errors.Select(e => e.PropertyName).Distinct());
    }

    [Fact]
    public void BadEmail_Fails()
    {
        Assert.Equal("ProspectEmail", Assert.Single(_sut.Validate(Valid() with { ProspectEmail = "not-an-email" }).Errors).PropertyName);
    }

    [Fact]
    public void TooLongNotes_Fails()
    {
        Assert.False(_sut.Validate(Valid() with { Notes = new string('x', Tour.NotesMaxLength + 1) }).IsValid);
    }

    [Fact]
    public void ChangeStatus_UndefinedOrMissingStatus_Fails()
    {
        var validator = new ChangeStatusRequestValidator();

        Assert.False(validator.Validate(new ChangeStatusRequest()).IsValid);
        Assert.False(validator.Validate(new ChangeStatusRequest { Status = (TourStatus)99 }).IsValid);
        Assert.True(validator.Validate(new ChangeStatusRequest { Status = TourStatus.Cancelled }).IsValid);
    }
}
