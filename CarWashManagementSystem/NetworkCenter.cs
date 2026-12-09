using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarWashManagementSystem
{
    /// <summary>
    /// Integrated TCP server/client console for distributing wash queue events between stations.
    /// Messages are UTF-8, newline-framed records so multiple messages can share one TCP stream.
    /// </summary>
    public sealed class NetworkCenter : Form
    {
        private readonly TextBox txtAddress = new TextBox();
        private readonly TextBox txtPort = new TextBox();
        private readonly TextBox txtMessage = new TextBox();
        private readonly Button btnStart = new Button();
        private readonly Button btnStop = new Button();
        private readonly Button btnConnect = new Button();
        private readonly Button btnDisconnect = new Button();
        private readonly Button btnSend = new Button();
        private readonly Label lblServer = new Label();
        private readonly Label lblClient = new Label();
        private readonly Label lblClients = new Label();
        private readonly ListBox lstLog = new ListBox();
        private readonly TcpWashServer server;
        private readonly TcpWashClient client;
        private readonly Action<string> serverLogHandler;
        private readonly Action<int> serverCountHandler;
        private readonly Action<string> clientMessageHandler;
        private readonly Action<string> clientStateHandler;
        private readonly Action<string> clientLogHandler;

        public NetworkCenter()
        {
            Text = "ShineWash | Network Center";
            BackColor = Color.FromArgb(246, 249, 251);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(760, 510);
            StartPosition = FormStartPosition.CenterParent;

            SynchronizationContext ui = SynchronizationContext.Current;
            server = NetworkRuntime.Server;
            serverLogHandler = message => Post(ui, () => AddLog(message));
            serverCountHandler = count => Post(ui, () => { if (!IsDisposed) lblClients.Text = "Connected clients: " + count; });
            client = new TcpWashClient();
            clientMessageHandler = message => Post(ui, () => AddLog("Received: " + message));
            clientStateHandler = state => Post(ui, () =>
            {
                if (IsDisposed) return;
                lblClient.Text = "Client: " + state;
                bool connected = state.StartsWith("connected", StringComparison.OrdinalIgnoreCase);
                btnConnect.Enabled = !connected;
                btnDisconnect.Enabled = connected;
                btnSend.Enabled = connected;
            });
            clientLogHandler = message => Post(ui, () => AddLog(message));
            server.Log += serverLogHandler;
            server.ClientCountChanged += serverCountHandler;
            client.MessageReceived += clientMessageHandler;
            client.StateChanged += clientStateHandler;
            client.Log += clientLogHandler;

            BuildInterface();
            if (server.IsRunning)
            {
                lblServer.Text = "Server: listening on port " + server.Port;
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            lblClients.Text = "Connected clients: " + server.ClientCount;
            FormClosed += (sender, e) =>
            {
                server.Log -= serverLogHandler;
                server.ClientCountChanged -= serverCountHandler;
                client.MessageReceived -= clientMessageHandler;
                client.StateChanged -= clientStateHandler;
                client.Log -= clientLogHandler;
                client.Dispose();
            };
        }

        private void BuildInterface()
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 88, BackColor = Color.FromArgb(26, 43, 64) };
            header.Controls.Add(new Label
            {
                Text = "Network Center",
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                Location = new Point(24, 14)
            });
            header.Controls.Add(new Label
            {
                Text = "Share wash order updates between ShineWash stations over TCP.",
                AutoSize = true,
                ForeColor = Color.FromArgb(210, 224, 234),
                Location = new Point(29, 55)
            });

            Panel body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24) };
            FlowLayoutPanel settings = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 104, WrapContents = true };
            settings.Controls.Add(MakeLabel("Server IP"));
            txtAddress.Text = "127.0.0.1";
            txtAddress.Width = 145;
            settings.Controls.Add(txtAddress);
            settings.Controls.Add(MakeLabel("Port"));
            txtPort.Text = "5055";
            txtPort.Width = 75;
            settings.Controls.Add(txtPort);
            ConfigureButton(btnStart, "Start server", 115);
            btnStart.Click += async (sender, e) => await StartServerAsync();
            settings.Controls.Add(btnStart);
            ConfigureButton(btnStop, "Stop server", 105);
            btnStop.Enabled = false;
            btnStop.Click += async (sender, e) => await StopServerAsync();
            settings.Controls.Add(btnStop);
            ConfigureButton(btnConnect, "Connect client", 120);
            btnConnect.Click += async (sender, e) => await ConnectClientAsync();
            settings.Controls.Add(btnConnect);
            ConfigureButton(btnDisconnect, "Disconnect", 105);
            btnDisconnect.Enabled = false;
            btnDisconnect.Click += async (sender, e) => await client.DisconnectAsync();
            settings.Controls.Add(btnDisconnect);

            FlowLayoutPanel state = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34 };
            lblServer.Text = "Server: stopped";
            lblServer.Width = 210;
            lblClients.Text = "Connected clients: 0";
            lblClients.Width = 200;
            lblClient.Text = "Client: disconnected";
            lblClient.Width = 260;
            state.Controls.Add(lblServer);
            state.Controls.Add(lblClients);
            state.Controls.Add(lblClient);

            lstLog.Dock = DockStyle.Fill;
            lstLog.HorizontalScrollbar = true;
            lstLog.IntegralHeight = false;

            Panel sendPanel = new Panel { Dock = DockStyle.Bottom, Height = 48 };
            txtMessage.Dock = DockStyle.Fill;
            ConfigureButton(btnSend, "Send", 95);
            btnSend.Dock = DockStyle.Right;
            btnSend.Enabled = false;
            btnSend.Click += async (sender, e) => await SendMessageAsync();
            sendPanel.Controls.Add(txtMessage);
            sendPanel.Controls.Add(btnSend);

            body.Controls.Add(lstLog);
            body.Controls.Add(sendPanel);
            body.Controls.Add(state);
            body.Controls.Add(settings);
            Controls.Add(body);
            Controls.Add(header);
        }

        private static Label MakeLabel(string text)
        {
            return new Label { Text = text, AutoSize = true, Margin = new Padding(8, 10, 3, 3) };
        }

        private static void ConfigureButton(Button button, string text, int width)
        {
            button.Text = text;
            button.Width = width;
            button.Height = 34;
            button.Margin = new Padding(5, 3, 5, 3);
        }

        private void Post(SynchronizationContext context, Action action)
        {
            if (context != null) context.Post(_ => { if (!IsDisposed && !Disposing) action(); }, null);
        }

        private int ReadPort()
        {
            int port;
            if (!Int32.TryParse(txtPort.Text.Trim(), out port) || port < 1 || port > 65535)
                throw new ArgumentException("Enter a port number between 1 and 65535.");
            return port;
        }

        private async Task StartServerAsync()
        {
            try
            {
                await server.StartAsync(ReadPort());
                lblServer.Text = "Server: listening on port " + ReadPort();
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex) { ShowNetworkError(ex); }
        }

        private async Task StopServerAsync()
        {
            try
            {
                await server.StopAsync();
                lblServer.Text = "Server: stopped";
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
            catch (Exception ex) { ShowNetworkError(ex); }
        }

        private async Task ConnectClientAsync()
        {
            try
            {
                IPAddress address;
                if (!IPAddress.TryParse(txtAddress.Text.Trim(), out address))
                    throw new ArgumentException("Enter a valid numeric IPv4 or IPv6 server address.");
                await client.ConnectAsync(address, ReadPort());
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                btnSend.Enabled = true;
            }
            catch (Exception ex) { ShowNetworkError(ex); }
        }

        private async Task SendMessageAsync()
        {
            string message = txtMessage.Text.Trim();
            if (message.Length == 0) { ShowNetworkError(new ArgumentException("Type a message before sending.")); return; }
            try
            {
                await client.SendAsync("MESSAGE|" + message.Replace("\r", " ").Replace("\n", " "));
                txtMessage.Clear();
            }
            catch (Exception ex) { ShowNetworkError(ex); }
        }

        private void AddLog(string message)
        {
            if (IsDisposed) return;
            lstLog.Items.Add(DateTime.Now.ToString("HH:mm:ss") + "  " + message);
            if (lstLog.Items.Count > 1000) lstLog.Items.RemoveAt(0);
            if (lstLog.Items.Count > 0) lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void ShowNetworkError(Exception ex)
        {
            AddLog("Error: " + ex.Message);
            MessageBox.Show(ex.Message, "Network operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    internal static class NetworkRuntime
    {
        internal static readonly TcpWashServer Server = new TcpWashServer();

        internal static void Shutdown()
        {
            Server.StopAsync().GetAwaiter().GetResult();
        }

        internal static Task BroadcastOrderUpdateAsync(string order, string status, string car)
        {
            return Server.BroadcastAsync("ORDER|" + Clean(order) + "|" + Clean(status) + "|" + Clean(car));
        }

        private static string Clean(string value)
        {
            return (value ?? String.Empty).Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
        }
    }

    internal sealed class TcpWashServer
    {
        private sealed class Peer
        {
            internal readonly TcpClient Client;
            internal readonly StreamReader Reader;
            internal readonly StreamWriter Writer;
            internal readonly SemaphoreSlim WriteLock = new SemaphoreSlim(1, 1);

            internal Peer(TcpClient client)
            {
                Client = client;
                NetworkStream stream = client.GetStream();
                Reader = new StreamReader(stream, new UTF8Encoding(false), false, 1024, true);
                Writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, true) { AutoFlush = true, NewLine = "\n" };
            }

            internal async Task SendAsync(string message)
            {
                await WriteLock.WaitAsync();
                try { await Writer.WriteLineAsync(message); }
                finally { WriteLock.Release(); }
            }

            internal void Close()
            {
                try { Client.Close(); } catch { }
            }
        }

        private readonly ConcurrentDictionary<string, Peer> peers = new ConcurrentDictionary<string, Peer>();
        private readonly object stateLock = new object();
        private TcpListener listener;
        private CancellationTokenSource shutdown;
        private int nextPeerId;
        private int listeningPort;

        internal event Action<string> Log;
        internal event Action<int> ClientCountChanged;
        internal bool IsRunning { get { lock (stateLock) return listener != null; } }
        internal int Port { get { lock (stateLock) return listeningPort; } }
        internal int ClientCount { get { return peers.Count; } }

        internal Task StartAsync(int port)
        {
            lock (stateLock)
            {
                if (listener != null) throw new InvalidOperationException("The server is already running.");
                TcpListener newListener = new TcpListener(IPAddress.Any, port);
                newListener.Start();
                listener = newListener;
                listeningPort = port;
                shutdown = new CancellationTokenSource();
                LogMessage("Server started and listening on 0.0.0.0:" + port + ".");
                Task.Run(() => AcceptLoopAsync(newListener, shutdown.Token));
            }
            return Task.FromResult(0);
        }

        private async Task AcceptLoopAsync(TcpListener activeListener, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    TcpClient client = await activeListener.AcceptTcpClientAsync();
                    string id = Interlocked.Increment(ref nextPeerId).ToString();
                    Peer peer = new Peer(client);
                    bool keepClient;
                    lock (stateLock)
                    {
                        keepClient = listener == activeListener && !token.IsCancellationRequested;
                        if (keepClient) peers[id] = peer;
                    }
                    if (!keepClient) { peer.Close(); break; }
                    NotifyCount();
                    LogMessage("Client " + id + " connected from " + client.Client.RemoteEndPoint + ".");
                    _ = Task.Run(() => HandlePeerAsync(id, peer, token)).ContinueWith(task =>
                    {
                        if (task.IsFaulted) LogMessage("Client " + id + " handler failed: " + task.Exception.GetBaseException().Message);
                    }, TaskContinuationOptions.OnlyOnFaulted);
                }
            }
            catch (ObjectDisposedException) { }
            catch (SocketException ex) { if (!token.IsCancellationRequested) LogMessage("Server socket error: " + ex.Message); }
        }

        private async Task HandlePeerAsync(string id, Peer peer, CancellationToken token)
        {
            try
            {
                string line;
                while (!token.IsCancellationRequested && (line = await peer.Reader.ReadLineAsync()) != null)
                {
                    LogMessage("Client " + id + " sent: " + line);
                    await BroadcastAsync("SERVER|" + line);
                }
            }
            catch (IOException ex) { if (!token.IsCancellationRequested) LogMessage("Client " + id + " communication error: " + ex.Message); }
            catch (ObjectDisposedException) { }
            finally
            {
                Peer removed;
                if (peers.TryRemove(id, out removed))
                {
                    removed.Close();
                    NotifyCount();
                    LogMessage("Client " + id + " disconnected.");
                }
            }
        }

        internal async Task BroadcastAsync(string message)
        {
            foreach (var item in peers)
            {
                try { await item.Value.SendAsync(message); }
                catch (Exception ex)
                {
                    LogMessage("Could not send to client " + item.Key + ": " + ex.Message);
                    item.Value.Close();
                }
            }
            LogMessage("Broadcast to " + peers.Count + " client(s): " + message);
        }

        internal async Task StopAsync()
        {
            TcpListener oldListener;
            CancellationTokenSource oldShutdown;
            lock (stateLock)
            {
                oldListener = listener;
                oldShutdown = shutdown;
                if (oldListener == null) return;
                listener = null;
                listeningPort = 0;
                shutdown = null;
            }
            oldShutdown.Cancel();
            oldListener.Stop();
            foreach (var item in peers)
            {
                Peer peer;
                if (peers.TryRemove(item.Key, out peer)) peer.Close();
            }
            NotifyCount();
            oldShutdown.Dispose();
            LogMessage("Server stopped; active clients were disconnected.");
            await Task.FromResult(0);
        }

        private void NotifyCount()
        {
            Action<int> handler = ClientCountChanged;
            if (handler != null) handler(peers.Count);
        }

        private void LogMessage(string message)
        {
            Action<string> handler = Log;
            if (handler != null) handler(message);
        }
    }

    internal sealed class TcpWashClient : IDisposable
    {
        private readonly SemaphoreSlim writeLock = new SemaphoreSlim(1, 1);
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;
        private CancellationTokenSource disconnect;

        internal event Action<string> MessageReceived;
        internal event Action<string> StateChanged;
        internal event Action<string> Log;

        internal async Task ConnectAsync(IPAddress address, int port)
        {
            if (client != null) throw new InvalidOperationException("The client is already connected.");
            TcpClient newClient = new TcpClient();
            try
            {
                await newClient.ConnectAsync(address, port);
                NetworkStream stream = newClient.GetStream();
                client = newClient;
                reader = new StreamReader(stream, new UTF8Encoding(false), false, 1024, true);
                writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, true) { AutoFlush = true, NewLine = "\n" };
                disconnect = new CancellationTokenSource();
                StateChanged?.Invoke("connected to " + address + ":" + port);
                Log?.Invoke("Connected to " + address + ":" + port + ".");
                _ = Task.Run(() => ReceiveLoopAsync(disconnect.Token)).ContinueWith(task =>
                {
                    if (task.IsFaulted) Log?.Invoke("Client receive loop failed: " + task.Exception.GetBaseException().Message);
                }, TaskContinuationOptions.OnlyOnFaulted);
            }
            catch { newClient.Close(); throw; }
        }

        internal async Task SendAsync(string message)
        {
            if (client == null || !client.Connected) throw new InvalidOperationException("Connect to a server before sending.");
            await writeLock.WaitAsync();
            try { await writer.WriteLineAsync(message); }
            catch (IOException ex) { Log?.Invoke("Send failed: " + ex.Message); throw; }
            finally { writeLock.Release(); }
        }

        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            try
            {
                string line;
                while (!token.IsCancellationRequested && (line = await reader.ReadLineAsync()) != null)
                {
                    Action<string> handler = MessageReceived;
                    if (handler != null) handler(line);
                }
            }
            catch (IOException ex) { if (!token.IsCancellationRequested) Log?.Invoke("Receive failed: " + ex.Message); }
            catch (ObjectDisposedException) { }
            finally
            {
                if (!token.IsCancellationRequested)
                {
                    CloseConnection();
                    StateChanged?.Invoke("disconnected by server");
                }
            }
        }

        internal Task DisconnectAsync()
        {
            CloseConnection();
            StateChanged?.Invoke("disconnected");
            Log?.Invoke("Disconnected from server.");
            return Task.FromResult(0);
        }

        private void CloseConnection()
        {
            CancellationTokenSource old = disconnect;
            disconnect = null;
            if (old != null) { old.Cancel(); old.Dispose(); }
            TcpClient oldClient = client;
            client = null;
            reader = null;
            writer = null;
            if (oldClient != null) oldClient.Close();
        }

        public void Dispose()
        {
            CloseConnection();
            writeLock.Dispose();
        }
    }
}
