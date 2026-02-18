using Application.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain.DTOs;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Windows;

namespace Presentation.ViewModels;

public partial class CreateCompanyViewModel : ObservableValidator
{
    private readonly CompanyService _companyService;
    private readonly MainViewModel _mainViewModel;

    [ObservableProperty]
    [Required(ErrorMessage = "Company name is required")]
    [MinLength(3, ErrorMessage = "Company name must be at least 3 characters")]
    private string compName = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "GSTIN is required")]
    private string gSTIN = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "Country is required")]
    private string country = string.Empty;

    [ObservableProperty]
    [Required(ErrorMessage = "State is required")]
    private string state = string.Empty;

    public CreateCompanyViewModel(CompanyService companyService, MainViewModel mainViewModel)
    {
        _companyService = companyService;
        _mainViewModel = mainViewModel;
    }

    [RelayCommand]
    public async Task CreateCompany()
    {
        ValidateAllProperties();
        if (HasErrors) return;

        try
        {
            var dto = new CompanyDto
            {
                CompanyName = CompName,
                GSTIN = GSTIN,
                Country = Country,
                State = State
            };

            await _companyService.CreateCompanyAsync(dto);
            _mainViewModel.ShowNotification("Company Created Successfully!");
            NavigateBack();
        }
        catch (Exception ex)
        {
            _mainViewModel.ShowNotification($"Error: {ex.Message}", isError: true);
        }
    }

    [RelayCommand]
    public void NavigateBack()
    {
        _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(StartViewModel));
    }
}
