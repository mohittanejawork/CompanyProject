using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _context;

    public AccountRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Account account)
    {
        _context.Accounts.Add(account);
        _context.SaveChanges();
    }

    public List<Account> GetByCompany(int companyId)
    {
        return _context.Accounts.Where(a => a.CompanyId == companyId).ToList();
    }

    public List<Account> GetByUser(int userId)
    {
        return _context.Accounts.Where(a => a.UserId == userId).ToList();
    }

    public async Task AddAsync(Account account)
    {
        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Account>> GetByCompanyAsync(int companyId)
    {
        return await _context.Accounts.Where(a => a.CompanyId == companyId).ToListAsync();
    }

    public async Task<List<Account>> GetByUserAsync(int userId)
    {
        return await _context.Accounts.Where(a => a.UserId == userId).ToListAsync();
    }
}
