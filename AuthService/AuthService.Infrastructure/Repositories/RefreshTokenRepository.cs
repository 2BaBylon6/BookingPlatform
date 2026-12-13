using Application.Interfaces.Repositories;
using Domain.Models;
using Infrastructure.Mappings;
using Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AuthDbContext _context;

    public RefreshTokenRepository(AuthDbContext context)
    {
        _context = context;
        
    }

    public async Task<RefreshToken?> AddAsync(RefreshToken token)
    {
        var entity = RefreshTokenMapping.ToEntity(token);

        await _context.RefreshTokens.AddAsync(entity);
        await _context.SaveChangesAsync();

        return RefreshTokenMapping.ToDomain(entity).Value;
    }

    public async Task<RefreshToken?> GetByHashAsync(string tokenHash)
    {
        var entity = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash);

        if (entity == null)
            return null;

        return RefreshTokenMapping.ToDomain(entity).Value;
    }

    public async Task<bool> UpdateAsync(RefreshToken token)
    {
        var entity = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Id == token.Id);

        if (entity == null)
            return false;

        entity.RevokedAt = token.RevokedAt;

        await _context.SaveChangesAsync();
        return true;
    }
}