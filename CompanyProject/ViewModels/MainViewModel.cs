using CommunityToolkit.Mvvm.ComponentModel;
using System;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using System.Threading.Tasks;

using Presentation.Views;

namespace Presentation.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private object? _currentView;

    [ObservableProperty]
    private string? notificationMessage;

    [ObservableProperty]
    private bool isNotificationVisible;

    [ObservableProperty]
    private string notificationBackground = "SuccessBrush"; // Default to success

    [ObservableProperty]
    private bool isDarkMode;

    public MainViewModel()
    {
    }

    [RelayCommand]
    public void ToggleTheme()
    {
        IsDarkMode = !IsDarkMode;
        var app = (App)System.Windows.Application.Current;
        var themeUri = new Uri(IsDarkMode ? "Themes/DarkTheme.xaml" : "Themes/LightTheme.xaml", UriKind.Relative);
        
        // Replace the first MergedDictionary (the theme one)
        app.Resources.MergedDictionaries[0] = new System.Windows.ResourceDictionary { Source = themeUri };
    }

    public void ShowNotification(string message, bool isError = false)
    {
        NotificationMessage = message;
        NotificationBackground = isError ? "DangerBrush" : "SuccessBrush";
        IsNotificationVisible = true;
        
        // Auto-hide after 5 seconds
        Task.Delay(5000).ContinueWith(_ => IsNotificationVisible = false, TaskScheduler.FromCurrentSynchronizationContext());
    }
}
