using Application.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.DTOs;
using Domain.Globals;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;

namespace Presentation.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly UserService _userService;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private UserDto? selectedUser;

    [ObservableProperty]
    private ObservableCollection<UserDto> userList = new();

    public LoginViewModel(UserService userService, MainViewModel mainViewModel)
    {
        _userService = userService;
        _mainViewModel = mainViewModel;
        LoadUsers();
    }

    private async void LoadUsers()
    {
        if (GlobalVariables.CurrentCompanyId > 0)
        {
            var users = await _userService.GetUsersByCompanyAsync(GlobalVariables.CurrentCompanyId);
            UserList = new ObservableCollection<UserDto>(users);
        }
    }

    [RelayCommand]
    public async Task Login()
    {
        if (SelectedUser == null) return;
        
        var user = await _userService.ValidateUserAsync(SelectedUser.UserName, Password, GlobalVariables.CurrentCompanyId);
        if (user != null)
        {
            GlobalVariables.CurrentUserId = user.UserId;
            _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(DashboardViewModel));
        }
        else
        {
            _mainViewModel.ShowNotification("Invalid Credentials", isError: true);
        }
    }

    [RelayCommand]
    public void NavigateBack()
    {
        _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(LoadCompanyViewModel));
    }
}
