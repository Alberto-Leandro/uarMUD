using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using uarMUD.ViewModels;
using uarMUD.Core.Accessibility;
using System.Text;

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
                        App.Current.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            if (VisualTreeHelper.GetChildrenCount(OutputList) > 0)
                            {
                                Border border = VisualTreeHelper.GetChild(OutputList, 0) as Border;
                                ScrollViewer scrollViewer = border?.Child as ScrollViewer;
                                scrollViewer?.ScrollToEnd();
                            }
                        }), System.Windows.Threading.DispatcherPriority.Background);
                    }
                };
            }
            InputTextBox.Focus();
        };
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // 7 - Redirecionar digitação para o Input se o foco estiver no Output
        if (OutputList.IsFocused && IsTextInput(e.Key) && (Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Alt)) == 0)
        {
            InputTextBox.Focus();
            // O caractere será processado normalmente pelo TextBox agora que ele tem foco
        }

        // 1 - Simular NVDA+Seta Baixo (usando Ctrl+Down como atalho alternativo de leitura)
        if (e.Key == Key.Down && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            ReadFromCurrentToEnd();
            e.Handled = true;
        }

        // 2 - Navegação Ctrl+Home / Ctrl+End para listas
        if (Keyboard.Modifiers == ModifierKeys.Control)
        {
            if (e.Key == Key.Home)
            {
                if (FocusManager.GetFocusedElement(this) is ListBox lb)
                {
                    if (lb.Items.Count > 0) lb.SelectedIndex = 0;
                    ScrollAndFocus(lb);
                    e.Handled = true;
                }
            }
            else if (e.Key == Key.End)
            {
                if (FocusManager.GetFocusedElement(this) is ListBox lb)
                {
                    if (lb.Items.Count > 0) lb.SelectedIndex = lb.Items.Count - 1;
                    ScrollAndFocus(lb);
                    e.Handled = true;
                }
            }
        }
    }

    private bool IsTextInput(Key key)
    {
        // Verifica se a tecla produz texto (letras, números, espaço, etc)
        return (key >= Key.A && key <= Key.Z) ||
               (key >= Key.D0 && key <= Key.D9) ||
               (key >= Key.NumPad0 && key <= Key.NumPad9) ||
               key == Key.Space || key == Key.Oem1 || key == Key.OemQuotes;
    }

    private void ReadFromCurrentToEnd()
    {
        if (OutputList.IsFocused && OutputList.SelectedIndex != -1)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = OutputList.SelectedIndex; i < OutputList.Items.Count; i++)
            {
                sb.AppendLine(OutputList.Items[i].ToString());
            }
            NvdaController.Speak(sb.ToString());
        }
    }

    private void ScrollAndFocus(ListBox lb)
    {
        if (lb.SelectedItem == null) return;
        lb.ScrollIntoView(lb.SelectedItem);
        App.Current.Dispatcher.BeginInvoke(new Action(() =>
        {
            var container = lb.ItemContainerGenerator.ContainerFromIndex(lb.SelectedIndex) as ListBoxItem;
            container?.Focus();
        }), System.Windows.Threading.DispatcherPriority.Input);
    }

    private void OutputList_GotFocus(object sender, RoutedEventArgs e)
    {
        if (OutputList.Items.Count > 0)
        {
            // Sempre força a última linha ao entrar via TAB ou clique
            OutputList.SelectedIndex = OutputList.Items.Count - 1;

            App.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                OutputList.ScrollIntoView(OutputList.SelectedItem);
                var container = OutputList.ItemContainerGenerator.ContainerFromIndex(OutputList.SelectedIndex) as ListBoxItem;
                if (container != null)
                {
                    container.Focus();
                    var peer = UIElementAutomationPeer.FromElement(container);
                    peer?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
                }
            }), System.Windows.Threading.DispatcherPriority.Input);
        }
    }

    private void Input_KeyDown(object sender, KeyEventArgs e)
    {
        var viewModel = DataContext as GameViewModel;
        if (viewModel == null) return;

        if (e.Key == Key.Enter)
        {
            // 6 - Se estiver em um comando antigo do histórico e apertar Enter
            // O ViewModel já trata a adição ao final no ExecuteSend
            if (viewModel.SendCommand.CanExecute(null) == true)
            {
                viewModel.SendCommand.Execute(null);
                InputTextBox.Text = string.Empty;
            }
            e.Handled = true;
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
