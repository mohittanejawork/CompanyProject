using Domain.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class UserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateUserAsync(UserDto userDto)
    {
        var user = new User
        {
            UserName = userDto.UserName,
            Password = userDto.Password,
            CompanyId = userDto.CompanyId
        };
        await _repository.AddAsync(user);
    }

    public async Task<UserDto?> ValidateUserAsync(string userName, string password, int companyId)
    {
        var user = await _repository.GetAsync(userName, password, companyId);
        if (user == null) return null;

        return new UserDto
        {
            UserId = user.UserId,
            UserName = user.UserName,
            CompanyId = user.CompanyId
        };
    }
    
    public async Task<List<UserDto>> GetUsersByCompanyAsync(int companyId)
    {
        var users = await _repository.GetByCompanyAsync(companyId);
        return users.Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                CompanyId = u.CompanyId
            })
            .ToList();
    }
}
