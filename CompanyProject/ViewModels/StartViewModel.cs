using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Presentation.ViewModels;

public partial class StartViewModel : ObservableObject
{
    private readonly MainViewModel _mainViewModel;

    public StartViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    [RelayCommand]
    public void CreateCompany()
    {
        _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(CreateCompanyViewModel));
    }

    [RelayCommand]
    public void LoadCompany()
    {
        _mainViewModel.CurrentView = App.ServiceProvider.GetService(typeof(LoadCompanyViewModel));
    }
}
