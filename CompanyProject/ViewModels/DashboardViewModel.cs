using Application.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.DTOs;
using Domain.Globals;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Presentation.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly AccountService _accountService;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    private ObservableCollection<AccountDto> accounts = new();

    public DashboardViewModel(AccountService accountService, MainViewModel mainViewModel)
    {
        _accountService = accountService;
        _mainViewModel = mainViewModel;
        _ = LoadAccounts();
    }

    public async Task LoadAccounts()
    {
        var accounts = await _accountService.GetAccountsAsync(GlobalVariables.CurrentCompanyId, GlobalVariables.CurrentUserId);
        Accounts = new ObservableCollection<AccountDto>(accounts);
    }

    [RelayCommand]
    public void CreateUser() => _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(CreateUserViewModel));

    [RelayCommand]
    public void LoadUser() => _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(LoadUserViewModel));

    [RelayCommand]
    public void CreateAccount() => _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(CreateAccountViewModel));

    [RelayCommand]
    public void LoadAccount() => _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(LoadAccountViewModel));

    [RelayCommand]
    public void CloseCompany()
    {
        GlobalVariables.CurrentCompanyId = 0;
        GlobalVariables.CurrentUserId = 0;
        _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(StartViewModel));
    }
}
