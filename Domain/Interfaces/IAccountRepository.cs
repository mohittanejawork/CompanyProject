using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IAccountRepository
{
    void Add(Account account);
    Task AddAsync(Account account);
    List<Account> GetByCompany(int companyId);
    Task<List<Account>> GetByCompanyAsync(int companyId);
    List<Account> GetByUser(int userId);
    Task<List<Account>> GetByUserAsync(int userId);
}
