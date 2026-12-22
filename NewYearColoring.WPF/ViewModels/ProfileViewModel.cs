using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.Domain.Entities;
using NewYearColoring.WPF.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.WPF.ViewModels
{
    public partial class ProfileViewModel : ObservableObject
    {
        private readonly AppState _state;

        public ProfileViewModel(AppState state)
        {
            _state = state;
        }

        public string UserName => _state.CurrentUser?.Login ?? "Гость";

        [RelayCommand]
        private void Logout()
        {
            _state.CurrentUser = null;                
            LogoutRequested?.Invoke();
        }

        public event System.Action? LogoutRequested;
        [ObservableProperty] private ObservableCollection<UserWork> _works = new();
        [ObservableProperty] private string _searchQuery = string.Empty;
        [ObservableProperty] private string _filter = "Все";
    }
}
