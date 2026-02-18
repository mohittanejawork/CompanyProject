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

public partial class CreateAccountViewModel : ObservableValidator
{
    private readonly AccountService _accountService;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    [Required(ErrorMessage = "Account name is required")]
    private string accName = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Account group is required")]
    private string accGroup = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Opening balance is required")]
    [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Invalid amount format")]
    private string balance = string.Empty;

    public CreateAccountViewModel(AccountService accountService, MainViewModel mainViewModel)
    {
        _accountService = accountService;
        _mainViewModel = mainViewModel;
    }

    [RelayCommand]
    public async Task CreateAccount()
    {
        ValidateAllProperties();
        if (HasErrors) return;

        try
        {
            decimal.TryParse(Balance, out decimal balanceValue);

            var dto = new AccountDto
            {
                AccountName = AccName,
                AccountGroup = AccGroup,
                Balance = balanceValue,
                UserId = GlobalVariables.CurrentUserId,
                CompanyId = GlobalVariables.CurrentCompanyId
            };

            await _accountService.CreateAccountAsync(dto);
            _mainViewModel.ShowNotification("Account Created Successfully!");
            ContinueToDashboard();
        }
        catch (Exception ex)
        {
            _mainViewModel.ShowNotification($"Error: {ex.Message}", isError: true);
        }
    }

    [RelayCommand]
    public void ContinueToDashboard() => _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(DashboardViewModel));
}
