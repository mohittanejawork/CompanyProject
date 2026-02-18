using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public User? Get(string username, string password, int companyId)
    {
        return _context.Users.FirstOrDefault(u => u.UserName == username && u.Password == password && u.CompanyId == companyId);
    }

    public List<User> GetByCompany(int companyId)
    {
        return _context.Users.Where(u => u.CompanyId == companyId).ToList();
    }

    public async Task AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task<User?> GetAsync(string username, string password, int companyId)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.UserName == username && u.Password == password && u.CompanyId == companyId);
    }

    public async Task<List<User>> GetByCompanyAsync(int companyId)
    {
        return await _context.Users.Where(u => u.CompanyId == companyId).ToListAsync();
    }
}
