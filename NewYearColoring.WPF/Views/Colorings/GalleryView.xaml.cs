using NewYearColoring.WPF.ViewModels.Colorings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NewYearColoring.WPF.Views.Colorings
{
    /// <summary>
    /// Логика взаимодействия для GalleryView.xaml
    /// </summary>
    public partial class GalleryView : UserControl
    {
        public GalleryView()
        {
            InitializeComponent();
        }
        private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is GalleryViewModel vm && sender is FrameworkElement fe && fe.DataContext is NewYearColoring.Domain.Entities.Coloring c)
                vm.OpenCommand.Execute(c);
        }
    }
}
