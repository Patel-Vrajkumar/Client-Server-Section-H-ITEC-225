using CommonLibrary;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TaskClientJSON2025
{
    public class BackGroundClient
    {
        private TcpClient client;
        // Event callbacks used by the UI to react to network data
        public delegate void ReceiveHandler(string message);
        public event ReceiveHandler ReceiveHandlerEvent; // raw JSON string for diagnostics
        public delegate void UserListHandler(List<string> users);
        public event UserListHandler? UserListHandlerEvent; // receives updated user list from server
        public delegate void PictureHandler(PictureMessage pic);
        public event PictureHandler? PictureHandlerEvent; // receives picture payloads

        public bool IsConnected => client != null;

        public BackGroundClient(string host, int port)
        {
            try
            {
                // Establish TCP connection to server and start async receive loop
                this.client = new TcpClient(host, port);
                Task.Run(Receive);
            }
            catch { }
        }
        public async Task<string> Receive()
        {
            NetworkStream stream = this.client.GetStream();
            byte[] buffer = new byte[200000];
            string message = "";
            while (true)
            {
                // Read raw bytes from the TCP stream and decode as UTF-8 JSON
                int bytesRead = await stream.ReadAsync(buffer,0, buffer.Length);
                message = Encoding.UTF8.GetString(buffer,0, bytesRead);
                ReceiveHandlerEvent?.Invoke(message); // allow UI/log to show incoming JSON

                // Parse the JSON envelope and dispatch by MessageType
                JObject recData;
                try { recData = JObject.Parse(message); } catch { continue; }
                if (recData["Type"] == null || recData["Payload"] == null) continue;
                MessageType messageType = (MessageType)Enum.Parse(typeof(MessageType), recData["Type"].ToString(), true);
                switch(messageType)
                {
                    case MessageType.StrMess:
                        // Broadcast chat message to everyone: { message, from }
                        var sm = recData["Payload"].ToObject<StringMessage>();
                        break;
                    case MessageType.PrivateMess:
                        // Private chat message: { message, from, to }
                        var pm = recData["Payload"].ToObject<PrivateMessage>();
                        break;
                    case MessageType.ConnectMess:
                        // Connection/user-list management.
                        // Payload may be either ConnectMessage or list of usernames.
                        if (recData["Payload"]["users"] != null)
                        {
                            var users = recData["Payload"]["users"].ToObject<List<string>>();
                            UserListHandlerEvent?.Invoke(users); // update UI with connected users
                        }
                        break;
                    case MessageType.PicMess:
                        // Picture broadcast: base64 image data + description + sender
                        var pic = recData["Payload"].ToObject<PictureMessage>();
                        PictureHandlerEvent?.Invoke(pic);
                        break;
                }
            }
        }
        public void Close()
        {
            this.client.Close();
        }
        public async Task SendMessage(string message)
        {
            // Sends a raw JSON string to the server over TCP
            byte[] data = Encoding.UTF8.GetBytes(message);
            NetworkStream stream = client.GetStream();
            await stream.WriteAsync(data,0, data.Length);
        }

        public async Task SendJSONMessage(MessageType type, object payload)
        {
            // Wraps all client-to-server messages in a simple JSON envelope { Type, Payload }
            var messageObject = new { Type = type.ToString(), Payload = payload };
            string message = Newtonsoft.Json.JsonConvert.SerializeObject(messageObject);
            await SendMessage(message);
        }

        // Client API:
        // - SendConnect: announce username so server can track users
        public Task SendConnect(string username) => SendJSONMessage(MessageType.ConnectMess,new ConnectMessage{ username = username});
        // - SendChat: broadcast message to all connected clients
        public Task SendChat(string text,string from) => SendJSONMessage(MessageType.StrMess,new StringMessage{ message = text, from = from});
        // - SendPrivate: direct message to a single recipient (to)
        public Task SendPrivate(string text,string from,string to) => SendJSONMessage(MessageType.PrivateMess,new PrivateMessage{ message = text, from = from, to = to});
        // - SendPicture: broadcast an image (base64) with a description
        public Task SendPicture(string base64,string from,string description) => SendJSONMessage(MessageType.PicMess,new PictureMessage{ imageBase64 = base64, description = description, from = from});
    }
}
