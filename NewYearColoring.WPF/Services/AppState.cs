using CommunityToolkit.Mvvm.ComponentModel;
using NewYearColoring.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.WPF.Services
{
    public partial class AppState : ObservableObject
    {
        [ObservableProperty] private User? _currentUser;         
        [ObservableProperty] private string _mode = "Coloring";  
        public bool IsGuest => CurrentUser is null;
        partial void OnCurrentUserChanged(User? value) => OnPropertyChanged(nameof(IsGuest));
    }
}
