using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using uarMUD.ViewModels;
using uarMUD.Views;

namespace uarMUD;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var viewModel = new ConnectionViewModel();
        DataContext = viewModel;

        viewModel.OnConnectionRequest += (s, e) =>
        {
            var gameWindow = new GameWindow();
            gameWindow.DataContext = new GameViewModel(viewModel.Client!);
            gameWindow.Show();
            this.Close();
        };
    }
}