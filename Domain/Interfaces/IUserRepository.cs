using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IUserRepository
{
    void Add(User user);
    Task AddAsync(User user);
    User? Get(string username, string password, int companyId);
    Task<User?> GetAsync(string username, string password, int companyId);
    List<User> GetByCompany(int companyId);
    Task<List<User>> GetByCompanyAsync(int companyId);
}
