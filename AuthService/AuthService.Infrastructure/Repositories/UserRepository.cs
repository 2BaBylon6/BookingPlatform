using Application.Interfaces.Repositories;
using CSharpFunctionalExtensions;
using Domain.Models;
using Domain.ValueObjects;
using Infrastructure.Mappings;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly AuthDbContext _context;
    
        public UsersRepository(AuthDbContext context)
        {
            _context = context;
            
        }
        public async Task<bool> ExistsEmailAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            var entity = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Email == email);
            return UserMapping.ToDomain(entity).Value;
            
        }
        public async Task<User?> GetByIdAsync(Guid id)
        {
            var entity = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
            return UserMapping.ToDomain(entity).Value;
           
        }
        public async Task<User> AddAsync(User user)
        {
            var entity = UserMapping.ToEntity(user);

            await _context.Users.AddAsync(entity);
            await _context.SaveChangesAsync();

            return UserMapping.ToDomain(entity).Value;
        }

        public async Task<Result> UpdateAsync(User user)
        {
            var entity = UserMapping.ToEntity(user);

            _context.Users.Update(entity);
            await _context.SaveChangesAsync();
            return Result.Success();
        }


        public async Task<bool> UpdateFieldsAsync(
        Guid id,
        string? email,
        string? passwordHash,
        FullName fullName,
        PhoneNumber phoneNumber,
        string? city)
        {
            var rowsAffected = await _context.Users
                .Where(x => x.Id == id)
                .ExecuteUpdateAsync(setters => setters

                    .SetProperty(
                        x => x.Email,
                        x => email ?? x.Email)

                    .SetProperty(
                        x => x.Password,
                        x => passwordHash ?? x.Password)

                    .SetProperty(
                        x => x.FullName,
                        fullName)

                    .SetProperty(
                        x => x.PhoneNumber,
                        phoneNumber)

                    .SetProperty(
                        x => x.City,
                        x => city ?? x.City));

            return rowsAffected > 0;
        }
    }
}
