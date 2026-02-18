using Application.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.DTOs;
using Domain.Globals;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Presentation.ViewModels;

public partial class LoadUserViewModel : ObservableObject
{
    private readonly UserService _userService;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    private ObservableCollection<UserDto> userList = new();

    public LoadUserViewModel(UserService userService, MainViewModel mainViewModel)
    {
        _userService = userService;
        _mainViewModel = mainViewModel;
        _ = LoadUsers();
    }

    private async Task LoadUsers()
    {
        var users = await _userService.GetUsersByCompanyAsync(GlobalVariables.CurrentCompanyId);
        UserList = new ObservableCollection<UserDto>(users);
    }

    [RelayCommand]
    public void ContinueToDashboard() => _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(DashboardViewModel));
}
