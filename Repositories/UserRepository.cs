using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Models;

namespace UserManagement.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;


    public async Task<List<User>> GetAllAsync()
    {
        return await _db.Users.AsNoTracking().ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _db.Users.FindAsync(id);
    }

    public async Task<User> AddAsync(User user)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }
    public async Task<User?> UpdateAsync(User user)
    {
        var existing = await _db.Users.FindAsync(user.Id);
        if (existing == null) return null;
        existing.FirstName = user.FirstName;
        existing.LastName = user.LastName;
        existing.Email = user.Email;
        existing.Phone = user.Phone;
        existing.Gender = user.Gender;
        existing.Address = user.Address;
        await _db.SaveChangesAsync();
        return existing;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var e = await _db.Users.FindAsync(id);
        if (e == null) return false;
        _db.Users.Remove(e);
        await _db.SaveChangesAsync();
        return true;
    }

}