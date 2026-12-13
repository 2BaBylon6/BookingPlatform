using CSharpFunctionalExtensions;
using Domain.Models;
using Domain.ValueObjects;

namespace Application.Interfaces.Repositories
{
    public interface IUsersRepository
    {
        Task<User> AddAsync(User user);
        Task<bool> ExistsEmailAsync(string email);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task<Result> UpdateAsync(User user);
        Task<bool> UpdateFieldsAsync(Guid id, string? email, string? passwordHash, FullName fullName, PhoneNumber phoneNumber, string? city);
    }
}