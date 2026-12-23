using System.Windows;
using Gomoku.ViewModels;

namespace Gomoku
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
