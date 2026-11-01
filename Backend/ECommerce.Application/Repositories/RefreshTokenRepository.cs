using ECommerce.Application.Data;
using ECommerce.Application.Repositories.Interfaces;
using ECommerce.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace ECommerce.Application.Repositories {
    public class RefreshTokenRepository : IRefreshTokenRepository {
        public readonly AppDBContext _db;

        public RefreshTokenRepository(AppDBContext db) {
            _db = db;
        }
        public async Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash) {
            return await _db.RefreshTokens.FirstOrDefaultAsync(
                rt => rt.TokenHash == tokenHash
            );
        }
        public async Task AddRefreshTokenAsync(RefreshToken refreshToken) {
            await _db.RefreshTokens.AddAsync(refreshToken);
            await _db.SaveChangesAsync();
        }
        public async Task DeleteRefreshTokenAsync(RefreshToken refreshToken) {
            _db.RefreshTokens.Remove(refreshToken);
            await _db.SaveChangesAsync();
        }
    }
}
