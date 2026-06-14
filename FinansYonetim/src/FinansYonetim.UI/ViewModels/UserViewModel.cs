using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinansYonetim.Business.Exceptions;
using FinansYonetim.Business.Models;
using FinansYonetim.Business.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace FinansYonetim.UI.ViewModels;

public partial class UserViewModel : ObservableObject
{
    private readonly IUserService _userService;

    public ObservableCollection<UserModel> Users { get; } = new();
    public string[] Roller { get; } = ["Admin", "Kullanici", "Muhasebe"];

    [ObservableProperty] private bool _showForm;
    [ObservableProperty] private string _kullaniciAdi = string.Empty;
    [ObservableProperty] private string _adSoyad = string.Empty;
    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _rol = "Kullanici";

    public UserViewModel(IUserService userService)
    {
        _userService = userService;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        Users.Clear();
        foreach (var u in await _userService.GetAllAsync())
            Users.Add(u);
    }

    [RelayCommand]
    private void ShowNewForm()
    {
        ShowForm = true;
        KullaniciAdi = AdSoyad = Email = Password = string.Empty;
        Rol = "Kullanici";
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            var created = await _userService.CreateAsync(new UserKayitModel
            {
                KullaniciAdi = KullaniciAdi,
                AdSoyad = AdSoyad,
                Email = Email,
                Password = Password,
                Rol = Rol
            });
            Users.Insert(0, created);
            ShowForm = false;
            MessageBox.Show("Kullanici olusturuldu.", "Basarili", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Kullanici", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private async Task ToggleActiveAsync(UserModel? user)
    {
        if (user is null) return;
        try
        {
            await _userService.SetActiveAsync(user.Id, !user.IsActive);
            user.IsActive = !user.IsActive;
            OnPropertyChanged(nameof(Users));
            await LoadAsync();
        }
        catch (BusinessException ex)
        {
            MessageBox.Show(ex.Message, "Kullanici", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
