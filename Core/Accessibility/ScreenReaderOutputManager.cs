using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace uarMUD.Core.Accessibility;

public interface IScreenReaderDriver
{
    void Speak(string text);
    void Braille(string text);
    void Stop();
}

public class NvdaDriver : IScreenReaderDriver
{
    public void Speak(string text) => NvdaController.Speak(text);
    public void Braille(string text) => NvdaController.Braille(text);
    public void Stop() => NvdaController.Stop();
}

public class ScreenReaderOutputManager : IDisposable
{
    private readonly ConcurrentQueue<string> _speechQueue = new();
    private readonly CancellationTokenSource _cts = new();
    private readonly IScreenReaderDriver _driver;
    private bool _isSpeaking;
    private bool _isPaused;
    private bool _autoSpeakEnabled = true;

    public ScreenReaderOutputManager(IScreenReaderDriver? driver = null)
    {
        _driver = driver ?? new NvdaDriver();
        Task.Run(ProcessQueue, _cts.Token);
    }

    public bool AutoSpeakEnabled
    {
        get => _autoSpeakEnabled;
        set
        {
            _autoSpeakEnabled = value;
            if (!value) Stop();
        }
    }

    public void QueueSpeech(string text, bool interrupt = false)
    {
        if (string.IsNullOrWhiteSpace(text)) return;

        if (interrupt)
        {
            Stop();
        }

        if (_autoSpeakEnabled)
        {
            _speechQueue.Enqueue(text);
        }
    }

    public void Stop()
    {
        while (_speechQueue.TryDequeue(out _));
        _driver.Stop();
    }

    public void Pause()
    {
        _isPaused = true;
    }

    public void Resume()
    {
        _isPaused = false;
    }

    private async Task ProcessQueue()
    {
        try
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                if (!_isPaused && _speechQueue.TryDequeue(out var text))
                {
                    _driver.Speak(text);
                    _driver.Braille(text);

                    // Pequeno delay para evitar sobreposição excessiva se necessário
                    // O NVDA gerencia sua própria fila interna, mas aqui podemos controlar o fluxo
                    await Task.Delay(50, _cts.Token);
                }
                else
                {
                    await Task.Delay(100, _cts.Token);
                }
            }
        }
        catch (OperationCanceledException) { }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}
