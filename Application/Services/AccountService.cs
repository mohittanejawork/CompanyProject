using Domain.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class AccountService
{
    private readonly IAccountRepository _repository;

    public AccountService(IAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAccountAsync(AccountDto accountDto)
    {
        var account = new Account
        {
            AccountName = accountDto.AccountName,
            AccountGroup = accountDto.AccountGroup,
            Balance = accountDto.Balance,
            UserId = accountDto.UserId,
            CompanyId = accountDto.CompanyId
        };
        await _repository.AddAsync(account);
    }

    public async Task<List<AccountDto>> GetAccountsAsync(int companyId, int userId = 0)
    {
        List<Account> accounts;
        if (userId > 0)
        {
            // Show only user's accounts
            var userAccounts = await _repository.GetByUserAsync(userId);
            accounts = userAccounts.Where(a => a.CompanyId == companyId).ToList();
        }
        else
        {
            // Show all accounts for the company (UserId=0 means show all)
            accounts = await _repository.GetByCompanyAsync(companyId);
        }

        return accounts.Select(a => new AccountDto
        {
            AccountId = a.AccountId,
            AccountName = a.AccountName,
            AccountGroup = a.AccountGroup,
            Balance = a.Balance,
            UserId = a.UserId,
            CompanyId = a.CompanyId
        }).ToList();
    }
}
