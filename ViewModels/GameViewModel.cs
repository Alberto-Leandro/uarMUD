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
        set => SetProperty(ref _input, value);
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

    private void OnDataReceived(object? sender, string data)
    {
        App.Current.Dispatcher.Invoke(() =>
        {
            var lines = data.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            foreach (var line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    OutputLines.Add(line);
                    _screenReader.QueueSpeech(line);
                }
            }
        });
    }

    private void OnDisconnected(object? sender, EventArgs e)
    {
        App.Current.Dispatcher.Invoke(() =>
        {
            const string msg = "*** Desconectado do servidor ***";
            OutputLines.Add(msg);
            _screenReader.QueueSpeech(msg, interrupt: true);
        });
    }

    private async Task ExecuteSend()
    {
        var cmd = Input;
        _commandHistory.Add(cmd);
        _historyIndex = _commandHistory.Count;
        Input = string.Empty;
        await _mudClient.SendCommandAsync(cmd);
    }

    private void ExecutePreviousCommand()
    {
        if (_historyIndex > 0)
        {
            _historyIndex--;
            Input = _commandHistory[_historyIndex];
        }
    }

    private void ExecuteNextCommand()
    {
        if (_historyIndex < _commandHistory.Count - 1)
        {
            _historyIndex++;
            Input = _commandHistory[_historyIndex];
        }
        else
        {
            _historyIndex = _commandHistory.Count;
            Input = string.Empty;
        }
    }

    public void Dispose()
    {
        _screenReader.Dispose();
    }
}