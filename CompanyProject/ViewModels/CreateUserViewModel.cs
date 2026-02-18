using Application.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.DTOs;
using Domain.Globals;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Windows;

namespace Presentation.ViewModels;

public partial class CreateUserViewModel : ObservableValidator
{
    private readonly UserService _userService;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    [Required(ErrorMessage = "Username is required")]
    [MinLength(3, ErrorMessage = "Username must be at least 3 characters")]
    private string userName = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Password is required")]
    [MinLength(4, ErrorMessage = "Password must be at least 4 characters")]
    private string password = string.Empty;

    public CreateUserViewModel(UserService userService, MainViewModel mainViewModel)
    {
        _userService = userService;
        _mainViewModel = mainViewModel;
    }

    [RelayCommand]
    public async Task CreateUser()
    {
        ValidateAllProperties();
        if (HasErrors) return;

        var dto = new UserDto
        {
            UserName = UserName,
            Password = Password,
            CompanyId = GlobalVariables.CurrentCompanyId
        };

        try
        {
            await _userService.CreateUserAsync(dto);
            _mainViewModel.ShowNotification("User Created Successfully!");
            ContinueToDashboard();
        }
        catch (Exception ex)
        {
            _mainViewModel.ShowNotification($"Error: {ex.Message}", isError: true);
        }
    }

    [RelayCommand]
    public void ContinueToDashboard()
    {
        _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(DashboardViewModel));
    }
}
