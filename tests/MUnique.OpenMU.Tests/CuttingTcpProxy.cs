// <copyright file="CuttingTcpProxy.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Tests;

using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Npgsql;

/// <summary>
/// A proxy in front of a PostgreSQL server, which can lose a connection right before or after the commit of a change of the market.
/// </summary>
internal sealed class CuttingTcpProxy : IDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _disposed = new();
    private readonly string _host;
    private readonly int _port;
    private int _mode;

    /// <summary>
    /// Initializes a new instance of the <see cref="CuttingTcpProxy"/> class, and starts it.
    /// </summary>
    /// <param name="connectionString">The connection string of the server.</param>
    public CuttingTcpProxy(string connectionString)
    {
        var settings = new NpgsqlConnectionStringBuilder(connectionString);
        this._host = settings.Host!;
        this._port = settings.Port;
        this._listener.Start();
        settings.Host = "127.0.0.1";
        settings.Port = ((IPEndPoint)this._listener.LocalEndpoint).Port;

        // The proxy has to read the messages.
        settings.SslMode = SslMode.Disable;
        settings.GssEncryptionMode = GssEncryptionMode.Disable;
        this.ConnectionString = settings.ConnectionString;
        _ = this.AcceptAsync();
    }

    private enum Mode
    {
        Forward,
        CutBeforeCommit,
        CutAfterCommit,
    }

    /// <summary>
    /// Gets the text of the commit with its terminator, because a transaction begins with the isolation level READ COMMITTED.
    /// </summary>
    private static ReadOnlySpan<byte> CommitMessage => "COMMIT\0"u8;

    /// <summary>
    /// Gets the connection string which leads to the server through this proxy.
    /// </summary>
    public string ConnectionString { get; }

    /// <summary>
    /// Gets a value indicating whether the requested cut happened.
    /// </summary>
    public bool HasCut { get; private set; }

    /// <summary>
    /// Loses the connection which sends the next commit of a new or changed market listing. The later ones work again.
    /// </summary>
    /// <param name="isCommitted">If set to <c>true</c>, the server carries out the commit, but its answer is lost. Otherwise, the server doesn't get the commit.</param>
    public void CutAtNextCommit(bool isCommitted)
    {
        this.HasCut = false;
        Interlocked.Exchange(ref this._mode, (int)(isCommitted ? Mode.CutAfterCommit : Mode.CutBeforeCommit));
    }

    /// <summary>
    /// Cancels a requested cut.
    /// </summary>
    public void Disarm() => Interlocked.Exchange(ref this._mode, (int)Mode.Forward);

    /// <inheritdoc />
    public void Dispose()
    {
        this._disposed.Cancel();
        this._listener.Stop();
    }

    private async Task AcceptAsync()
    {
        try
        {
            while (true)
            {
                var client = await this._listener.AcceptTcpClientAsync(this._disposed.Token).ConfigureAwait(false);
                _ = this.ForwardAsync(client);
            }
        }
        catch (Exception) when (this._disposed.IsCancellationRequested)
        {
            // It's over.
        }
    }

    private async Task ForwardAsync(TcpClient client)
    {
        using (client)
        using (var server = new TcpClient())
        {
            try
            {
                await server.ConnectAsync(this._host, this._port, this._disposed.Token).ConfigureAwait(false);
                client.NoDelay = true;
                server.NoDelay = true;
                var answers = server.GetStream().CopyToAsync(client.GetStream(), this._disposed.Token);
                await Task.WhenAny(answers, this.ForwardRequestsAsync(client, server)).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException or ObjectDisposedException)
            {
                // Both connections are closed now.
            }
        }
    }

    private async Task ForwardRequestsAsync(TcpClient client, TcpClient server)
    {
        var buffer = new byte[81920];
        var hasMarketChange = false;
        while (await client.GetStream().ReadAsync(buffer, this._disposed.Token).ConfigureAwait(false) is > 0 and var count)
        {
            var request = buffer.AsMemory(0, count);
            hasMarketChange |= request.Span.IndexOf("INTO data.\"MarketListing\""u8) >= 0 || request.Span.IndexOf("UPDATE data.\"MarketListing\""u8) >= 0;
            var mode = !hasMarketChange || request.Span.IndexOf(CommitMessage) < 0 ? Mode.Forward : (Mode)Interlocked.Exchange(ref this._mode, (int)Mode.Forward);
            if (mode == Mode.CutBeforeCommit)
            {
                this.HasCut = true;
                return;
            }

            if (mode == Mode.CutAfterCommit)
            {
                // The client is closed first, so that it can't get the answer.
                this.HasCut = true;
                client.Client.Close(0);
                await server.GetStream().WriteAsync(request, this._disposed.Token).ConfigureAwait(false);
                await Task.Delay(200, this._disposed.Token).ConfigureAwait(false);
                return;
            }

            await server.GetStream().WriteAsync(request, this._disposed.Token).ConfigureAwait(false);
        }
    }
}
