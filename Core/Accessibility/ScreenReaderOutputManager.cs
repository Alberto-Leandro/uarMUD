using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace uarMUD.Core.Accessibility;

public class ScreenReaderOutputManager : IDisposable
{
    private readonly ConcurrentQueue<string> _speechQueue = new();
    private readonly CancellationTokenSource _cts = new();
    private bool _isSpeaking;
    private bool _isPaused;
    private bool _autoSpeakEnabled = true;

    public ScreenReaderOutputManager()
    {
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
        NvdaController.Stop();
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
                    NvdaController.Speak(text);
                    NvdaController.Braille(text);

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
