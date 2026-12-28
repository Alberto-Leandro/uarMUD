using System.Windows.Input;
using TesteWPF.Core;

namespace uarMUD.ViewModels;

public class ConnectionViewModel : ViewModelBase
{
    private string _host = "debomud.org";
    private string _port = "4000";
    private bool _isConnecting;

    public string Host
    {
        get => _host;
        set => SetProperty(ref _host, value);
    }

    public string Port
    {
        get => _port;
        set => SetProperty(ref _port, value);
    }

    public bool IsConnecting
    {
        get => _isConnecting;
        set => SetProperty(ref _isConnecting, value);
    }

    public ICommand ConnectCommand { get; }

    public ConnectionViewModel()
    {
        ConnectCommand = new RelayCommand(ExecuteConnect, CanExecuteConnect);
    }

    private bool CanExecuteConnect(object? parameter)
    {
        return !string.IsNullOrWhiteSpace(Host) &&
               !string.IsNullOrWhiteSpace(Port) &&
               int.TryParse(Port, out _) &&
               !IsConnecting;
    }

    public MudClient? Client { get; private set; }

    private async void ExecuteConnect(object? parameter)
    {
        IsConnecting = true;
        try
        {
            var client = new MudClient();
            await client.ConnectAsync(Host, int.Parse(Port));
            Client = client;
            OnConnectionRequest?.Invoke(this, new ConnectionEventArgs(Host, int.Parse(Port)));
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Erro ao conectar: {ex.Message}");
        }
        finally
        {
            IsConnecting = false;
        }
    }

    public event EventHandler<ConnectionEventArgs>? OnConnectionRequest;
}

public class ConnectionEventArgs : EventArgs
{
    public string Host { get; }
    public int Port { get; }

    public ConnectionEventArgs(string host, int port)
    {
        Host = host;
        Port = port;
    }
}
