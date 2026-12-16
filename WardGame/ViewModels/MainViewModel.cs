using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WardGame.ViewModels;

/// <summary>Small observable base view model for upcoming data-bound screens.</summary>
public sealed class MainViewModel : INotifyPropertyChanged
{
    private string _pageTitle = "Добро пожаловать в WardGame";
    private string _pageSubtitle = "Управляй игровым ПК в одном месте.";

    public string PageTitle
    {
        get => _pageTitle;
        set => SetField(ref _pageTitle, value);
    }

    public string PageSubtitle
    {
        get => _pageSubtitle;
        set => SetField(ref _pageSubtitle, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
