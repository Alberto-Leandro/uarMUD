using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using uarMUD.ViewModels;

namespace uarMUD.Views;

public partial class GameWindow : Window
{
    public GameWindow()
    {
        InitializeComponent();

        Loaded += (s, e) =>
        {
            if (DataContext is GameViewModel viewModel)
            {
                viewModel.OutputLines.CollectionChanged += (senderCollection, args) =>
                {
                    if (args.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
                    {
                        // Scroll para o último item
                        App.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            if (VisualTreeHelper.GetChildrenCount(OutputList) > 0)
                            {
                                Border border = VisualTreeHelper.GetChild(OutputList, 0) as Border;
                                ScrollViewer scrollViewer = border?.Child as ScrollViewer;
                                scrollViewer?.ScrollToEnd();
                            }

                            if (OutputList.Items.Count > 0)
                            {
                                var lastItem = OutputList.ItemContainerGenerator.ContainerFromIndex(OutputList.Items.Count - 1) as UIElement;
                                if (lastItem != null)
                                {
                                    var peer = UIElementAutomationPeer.FromElement(lastItem);
                                    peer?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
                                }
                            }
                        }), System.Windows.Threading.DispatcherPriority.Background);
                    }
                };
            }
        };
    }

    private void Input_KeyDown(object sender, KeyEventArgs e)
    {
        var viewModel = DataContext as GameViewModel;
        if (viewModel == null) return;

        if (e.Key == Key.Enter)
        {
            if (viewModel.SendCommand.CanExecute(null) == true)
            {
                viewModel.SendCommand.Execute(null);
                // Limpa o histórico visual e garante foco no input
                InputTextBox.Text = string.Empty;
            }
        }
        else if (e.Key == Key.Up)
        {
            if (viewModel.PreviousCommand.CanExecute(null))
            {
                viewModel.PreviousCommand.Execute(null);
                InputTextBox.CaretIndex = InputTextBox.Text.Length;
            }
            e.Handled = true;
        }
        else if (e.Key == Key.Down)
        {
            if (viewModel.NextCommand.CanExecute(null))
            {
                viewModel.NextCommand.Execute(null);
                InputTextBox.CaretIndex = InputTextBox.Text.Length;
            }
            e.Handled = true;
        }
    }
}