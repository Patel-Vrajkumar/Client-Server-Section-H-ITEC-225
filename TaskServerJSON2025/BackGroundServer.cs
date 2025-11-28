using CommonLibrary;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TaskServerJSON2025
{
    public class BackGroundServer
    {
        private TcpListener listener; // TCP server socket listening for incoming client connections
        private bool running = false; // server loop flag
        private static List<TcpClient> clients = new List<TcpClient>(); // all connected client sockets
        private static Dictionary<TcpClient, string> clientUsers = new(); // maps client -> username for routing and user lists

        // Events surface server-side activity to the UI (diagnostics)
        public delegate void NewConnection(string msg);
        public event NewConnection? NewConnectionEvent; // "New connection made" or status text

        public delegate void NewMessage(string msg);
        public event NewMessage? NewMessageEvent; // raw JSON received from any client

        public delegate void NewPicture(Image img);
        public event NewPicture? NewPictureEvent; // decoded image when a picture message arrives

        public BackGroundServer(int port)
        {
            // Start a listener bound to any local interface on the given port
            this.listener = new TcpListener(IPAddress.Any, port);
        }
        public async Task Start()
        {
            // Begin accepting clients; for each connection spin a handler
            this.listener.Start();
            this.running = true;

            while (this.running)
            {
                TcpClient client = await this.listener.AcceptTcpClientAsync(); // await a new client
                clients.Add(client); // track the new client
                Task.Run(() => HandleClient(client)); // process reads asynchronously per client
                NewConnectionEvent?.Invoke("New connection made");
            }
        }

        public async Task HandleClient(TcpClient client)
        {
            try
            {
                NetworkStream stream = client.GetStream(); // bi-directional stream to the client
                byte[] buffer = new byte[200000]; // large buffer for JSON + image payloads
                int bytesRead;
                string message = "";
                // Read loop: each iteration processes one JSON envelope { Type, Payload }
                while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    message = Encoding.UTF8.GetString(buffer, 0, bytesRead); // decode incoming bytes
                    NewMessageEvent?.Invoke(message); // log/show raw JSON for diagnostics

                    // Parse JSON envelope and dispatch by MessageType
                    JObject recData;
                    try { recData = JObject.Parse(message); } catch { continue; }
                    if (recData["Type"] == null || recData["Payload"] == null) continue;
                    MessageType messageType = (MessageType)Enum.Parse(typeof(MessageType), recData["Type"].ToString(), true);

                    switch (messageType)
                    {
                        case MessageType.ConnectMess:
                            // Client announces a username so we can maintain a user list
                            var cm = recData["Payload"].ToObject<ConnectMessage>();
                            if (cm != null && !string.IsNullOrWhiteSpace(cm.username))
                            {
                                clientUsers[client] = cm.username; // register username for this connection
                                                                   // Broadcast updated user list to everyone: payload shape { users: List<string> }
                                var listPayload = new { users = clientUsers.Values.ToList() };
                                BroadcastJSON(MessageType.ConnectMess, listPayload);
                            }
                            break;
                        case MessageType.StrMess:
                            // Broadcast chat message to all connected clients
                            var sm = recData["Payload"].ToObject<StringMessage>();
                            if (sm != null)
                            {
                                // Enrich with sender if known (server-side authoritative from registry)
                                if (clientUsers.ContainsKey(client)) sm.from = clientUsers[client];
                                BroadcastJSON(MessageType.StrMess, sm); // forward to everyone
                            }
                            break;
                        case MessageType.PrivateMess:
                            // Route a direct message to a single recipient specified by pm.to
                            var pm = recData["Payload"].ToObject<PrivateMessage>();
                            if (pm != null)
                            {
                                if (clientUsers.ContainsKey(client)) pm.from = clientUsers[client]; // set sender
                                                                                                    // Resolve target client by username (case-insensitive)
                                var target = clientUsers.FirstOrDefault(kv => kv.Value.Equals(pm.to, StringComparison.OrdinalIgnoreCase)).Key;
                                if (target != null)
                                {
                                    SendJSON(target, MessageType.PrivateMess, pm); // deliver to recipient only
                                                                                   // Optional: echo to sender so they see their private message in UI
                                    SendJSON(client, MessageType.PrivateMess, pm);
                                }
                            }
                            break;
                        case MessageType.PicMess:
                            // Broadcast an image to all clients. Payload includes base64 data, description, and sender.
                            var pic = recData["Payload"].ToObject<PictureMessage>();
                            if (pic != null)
                            {
                                if (clientUsers.ContainsKey(client)) pic.from = clientUsers[client]; // set sender
                                Image img = ImageConvert.ConvertBase64ToImage(pic.imageBase64); // decode for server UI preview
                                NewPictureEvent?.Invoke(img); // UI can render or log the image
                                BroadcastJSON(MessageType.PicMess, pic); // forward same payload to all
                            }
                            break;
                    }
                }
                // Client disconnected: cleanup and notify others
                NewConnectionEvent?.Invoke("Connection lost");
                clients.Remove(client);
                clientUsers.Remove(client);
                client.Close();
                // Broadcast updated user list after disconnect
                var listPayload2 = new { users = clientUsers.Values.ToList() };
                BroadcastJSON(MessageType.ConnectMess, listPayload2);
            }
            catch
            {
                // On error, remove client and report status
                clients.Remove(client);
                clientUsers.Remove(client);
                NewConnectionEvent?.Invoke("Connection error");
            }
        }

        // Utility: send a raw JSON string to every connected client
        public static void SendToAllClients(string message)
        {
            foreach (var client in clients)
            {
                _ = SendMessage(client, message);
            }
        }
        // Low-level write of a UTF-8 JSON string to one client
        public static async Task SendMessage(TcpClient client, string message)
        {
            if (client == null) return;
            byte[] data = Encoding.UTF8.GetBytes(message);
            NetworkStream stream = client.GetStream();
            await stream.WriteAsync(data, 0, data.Length);
        }

        // Broadcast helper: wraps { Type, Payload } and sends to all
        private static async void BroadcastJSON(MessageType type, object payload)
        {
            var obj = new { Type = type.ToString(), Payload = payload };
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
            foreach (var c in clients.ToList())
            {
                try { await SendMessage(c, json); } catch { }
            }
        }
        // Targeted send helper: wraps { Type, Payload } and sends to one client
        private static async void SendJSON(TcpClient client, MessageType type, object payload)
        {
            var obj = new { Type = type.ToString(), Payload = payload };
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(obj);
            try { await SendMessage(client, json); } catch { }
        }

        // Server-originated picture broadcast (e.g., admin sends an image to all)
        public static void BroadcastPictureFromServer(Image image, string description)
        {
            try
            {
                using var ms = new System.IO.MemoryStream();
                image.Save(ms, image.RawFormat); // serialize to bytes
                var base64 = Convert.ToBase64String(ms.ToArray()); // convert to base64 for transport
                var pm = new PictureMessage { imageBase64 = base64, description = description, from = "SERVER" };
                BroadcastJSON(MessageType.PicMess, pm); // send to all clients as PicMess
            }
            catch { }
        }
    }
}
