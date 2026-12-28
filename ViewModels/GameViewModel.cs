using System.Collections.ObjectModel;
using System.Windows.Input;
using uarMUD.Core;
using uarMUD.Core.Accessibility;

namespace uarMUD.ViewModels;

public class GameViewModel : ViewModelBase, IDisposable
{
    private readonly MudClient _mudClient;
    private string _output = string.Empty;
    private string _input = string.Empty;
    private readonly ObservableCollection<string> _commandHistory = new();
    private readonly ObservableCollection<string> _outputLines = new();
    private int _historyIndex = -1;
    private readonly ScreenReaderOutputManager _screenReader;

    public string Output
    {
        get => _output;
        set => SetProperty(ref _output, value);
    }

    public ObservableCollection<string> OutputLines => _outputLines;

    public string Input
    {
        get => _input;
        set
        {
            if (SetProperty(ref _input, value))
            {
                OnInputChanged(value);
            }
        }
    }

    public ObservableCollection<string> CommandHistory => _commandHistory;

    public ICommand SendCommand { get; }
    public ICommand PreviousCommand { get; }
    public ICommand NextCommand { get; }

    public GameViewModel(MudClient mudClient)
    {
        _mudClient = mudClient;
        _mudClient.DataReceived += OnDataReceived;
        _mudClient.Disconnected += OnDisconnected;

        _screenReader = new ScreenReaderOutputManager();

        SendCommand = new RelayCommand(async _ => await ExecuteSend(), _ => !string.IsNullOrEmpty(Input));
        PreviousCommand = new RelayCommand(_ => ExecutePreviousCommand());
        NextCommand = new RelayCommand(_ => ExecuteNextCommand());
    }

    private void OnInputChanged(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            // Jogador começou a digitar, pausa a fala automática (VIPMud style)
            _screenReader.Pause();
        }
        else
        {
            // Campo de entrada limpo, retoma a fala
            _screenReader.Resume();
        }
    }

    private void ExecutePreviousCommand()
    {
        if (_commandHistory.Count > 0 && _historyIndex < _commandHistory.Count - 1)
        {
            _historyIndex++;
            Input = _commandHistory[_commandHistory.Count - 1 - _historyIndex];
        }
    }

    private void ExecuteNextCommand()
    {
        if (_historyIndex > 0)
        {
            _historyIndex--;
            Input = _commandHistory[_commandHistory.Count - 1 - _historyIndex];
        }
        else if (_historyIndex == 0)
        {
            _historyIndex = -1;
            Input = string.Empty;
        }
    }

    private void OnDataReceived(object? sender, string data)
    {
        // Garante que o UI thread atualize a propriedade
        App.Current.Dispatcher.Invoke(() =>
        {
            Output += data;
            var lines = data.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in lines)
            {
                OutputLines.Add(line);
                // Log para debug visual se necessário
                System.Diagnostics.Debug.WriteLine($"Mud Received: {line}");
                _screenReader.QueueSpeech(line);
            }
        });
    }

    private void OnDisconnected(object? sender, EventArgs e)
    {
        App.Current.Dispatcher.Invoke(() =>
        {
            const string msg = "*** Desconectado do servidor ***";
            Output += $"\n{msg}\n";
            OutputLines.Add(msg);
            _screenReader.QueueSpeech(msg, interrupt: true);
        });
    }

    private async Task ExecuteSend()
    {
        var cmd = Input;
        if (!string.IsNullOrWhiteSpace(cmd))
        {
            _commandHistory.Add(cmd);
            _historyIndex = -1;
        }
        Input = string.Empty;
        _screenReader.Resume(); // Garante retomada após envio
        _screenReader.Stop();   // Limpa fila pendente para dar prioridade ao novo estado
        await _mudClient.SendCommandAsync(cmd);
    }

    public void Dispose()
    {
        _screenReader.Dispose();
    }
}