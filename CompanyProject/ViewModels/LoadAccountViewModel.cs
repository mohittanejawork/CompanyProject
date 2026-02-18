using Application.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.DTOs;
using Domain.Globals;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Presentation.ViewModels;

public partial class LoadAccountViewModel : ObservableObject
{
    private readonly AccountService _accountService;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    private ObservableCollection<AccountDto> accounts = new();

    public LoadAccountViewModel(AccountService accountService, MainViewModel mainViewModel)
    {
        _accountService = accountService;
        _mainViewModel = mainViewModel;
        _ = LoadAccounts();
    }

    public async Task LoadAccounts()
    {
        var result = await _accountService.GetAccountsAsync(GlobalVariables.CurrentCompanyId, GlobalVariables.CurrentUserId);
        Accounts = new ObservableCollection<AccountDto>(result);
    }

    [RelayCommand]
    public void ContinueToDashboard() => _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(DashboardViewModel));
}
