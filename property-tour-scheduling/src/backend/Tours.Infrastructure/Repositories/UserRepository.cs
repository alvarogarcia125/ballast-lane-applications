using Microsoft.EntityFrameworkCore;
using Tours.Application.Interfaces;
using Tours.Domain.Users;

namespace Tours.Infrastructure.Repositories;

internal sealed class UserRepository(ToursDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct) =>
        db.Users.AnyAsync(u => u.Email == email, ct);

    public void Add(User user) => db.Users.Add(user);
}
