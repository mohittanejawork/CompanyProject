using Domain.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class CompanyService
{
    private readonly ICompanyRepository _repository;

    public CompanyService(ICompanyRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateCompanyAsync(CompanyDto companyDto)
    {
        var company = new Company
        {
            CompanyName = companyDto.CompanyName,
            GSTIN = companyDto.GSTIN,
            Country = companyDto.Country,
            State = companyDto.State
        };
        await _repository.AddAsync(company);
    }

    public async Task<List<CompanyDto>> GetAllCompaniesAsync()
    {
        var companies = await _repository.GetAllAsync();
        return companies.Select(c => new CompanyDto
        {
            CompanyId = c.CompanyId,
            CompanyName = c.CompanyName,
            GSTIN = c.GSTIN,
            Country = c.Country,
            State = c.State
        }).ToList();
    }
}
