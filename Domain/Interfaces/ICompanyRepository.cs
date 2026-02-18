using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface ICompanyRepository
{
    void Add(Company company);
    Task AddAsync(Company company);
    List<Company> GetAll();
    Task<List<Company>> GetAllAsync();
    Company? GetById(int id);
    Task<Company?> GetByIdAsync(int id);
}
