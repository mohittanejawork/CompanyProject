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

public partial class LoadCompanyViewModel : ObservableObject
{
    private readonly CompanyService _companyService;
    private readonly UserService _userService;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    private ObservableCollection<CompanyDto> companies = new();

    public LoadCompanyViewModel(CompanyService companyService, UserService userService, MainViewModel mainViewModel)
    {
        _companyService = companyService;
        _userService = userService;
        _mainViewModel = mainViewModel;
        LoadCompanies();
    }

    private async void LoadCompanies()
    {
        try
        {
            var companies = await _companyService.GetAllCompaniesAsync();
            Companies = new ObservableCollection<CompanyDto>(companies);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading companies: {ex.Message}");
        }
    }

    [RelayCommand]
    public async Task LoadCompany(CompanyDto company)
    {
        if (company == null) return;
        
        GlobalVariables.CurrentCompanyId = company.CompanyId;
        GlobalVariables.CurrentUserId = 0;

        var users = await _userService.GetUsersByCompanyAsync(company.CompanyId);
        if (users.Count > 0)
        {
            _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(LoginViewModel));
        }
        else
        {
            _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(DashboardViewModel));
        }
    }

    [RelayCommand]
    public void NavigateBack()
    {
        _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(StartViewModel));
    }
}
