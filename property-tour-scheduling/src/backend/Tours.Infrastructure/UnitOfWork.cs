using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Tours.Application.Exceptions;
using Tours.Application.Interfaces;

namespace Tours.Infrastructure;

/// <summary>
/// Saves changes and turns unique-index violations into <see cref="ConflictException"/>.
/// The services already pre-check the slot and the email with specific messages; this only
/// catches the rare race that slips past them, so it returns 409 instead of 500.
/// </summary>
internal sealed class UnitOfWork(ToursDbContext db) : IUnitOfWork
{
    public const string ConflictCode = "conflict";

    private const int SqlServerUniqueIndex = 2601;
    private const int SqlServerUniqueConstraint = 2627;

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw new ConflictException(ConflictCode, "The change conflicts with existing data. Refresh and try again.");
        }
    }

    private static bool IsUniqueViolation(DbUpdateException ex) => ex.InnerException switch
    {
        SqlException sql => sql.Number is SqlServerUniqueIndex or SqlServerUniqueConstraint,

        // SQLite (used by the tests) reports "UNIQUE constraint failed: <table>.<columns>".
        { } inner => inner.Message.Contains("UNIQUE constraint failed", StringComparison.Ordinal),
        _ => false,
    };
}
