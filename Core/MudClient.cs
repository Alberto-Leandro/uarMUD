using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace uarMUD.Core;

public class MudClient : IDisposable
{
    private TcpClient? _client;
    private NetworkStream? _stream;
    private CancellationTokenSource? _cts;
    private bool _isConnected;

    public event EventHandler<string>? DataReceived;
    public event EventHandler? Disconnected;

    public bool IsConnected => _isConnected;

    public async Task ConnectAsync(string host, int port)
    {
        _client = new TcpClient();
        await _client.ConnectAsync(host, port);
        _stream = _client.GetStream();
        _isConnected = true;
        _cts = new CancellationTokenSource();

        _ = ReadLoopAsync(_cts.Token);
    }

    private async Task ReadLoopAsync(CancellationToken token)
    {
        var buffer = new byte[4096];
        try
        {
            while (!token.IsCancellationRequested && _client?.Connected == true)
            {
                int bytesRead = await _stream!.ReadAsync(buffer, 0, buffer.Length, token);
                if (bytesRead == 0) break;

                string data = Encoding.GetEncoding("ISO-8859-1").GetString(buffer, 0, bytesRead);
                DataReceived?.Invoke(this, data);
            }
        }
        catch (Exception)
        {
            // Erro na leitura ou desconexão
        }
        finally
        {
            Disconnect();
        }
    }

    public async Task SendCommandAsync(string command)
    {
        if (!_isConnected || _stream == null) return;

        byte[] data = Encoding.GetEncoding("ISO-8859-1").GetBytes(command + "\n");
        await _stream.WriteAsync(data, 0, data.Length);
    }

    public void Disconnect()
    {
        _isConnected = false;
        _cts?.Cancel();
        _stream?.Dispose();
        _client?.Dispose();
        Disconnected?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        Disconnect();
        _cts?.Dispose();
    }
}