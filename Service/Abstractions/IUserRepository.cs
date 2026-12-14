using BusinessEsbjerg.Holiday.Domain.Entities;

namespace BusinessEsbjerg.Holiday.Service.Abstractions;

// Logins.
public interface IUserRepository

{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByEmployeeIdAsync(Guid employeeId, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);

    // Saves FailedLoginCount, LockoutEndUtc and PasswordHash after a login attempt or a new password.
    Task UpdateLoginStateAsync(User user, CancellationToken ct = default);
}
