using CommonLibrary;

namespace TaskClientJSON2025
{
    public partial class Form1 : Form
    {
        BackGroundClient client;
        private string currentUser = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Client_ReceiveHandlerEvent(string message)
        {
            this.BeginInvoke(new Action(() =>
            {
                txtIncoming.Text += message + "\r\n";
            }));
        }
        private void Client_UserListHandlerEvent(System.Collections.Generic.List<string> users)
        {
            this.BeginInvoke(new Action(() =>
            {
                lstUsers.Items.Clear();
                foreach (var u in users) lstUsers.Items.Add(u);
            }));
        }
        private void Client_PictureHandlerEvent(PictureMessage pic)
        {
            this.BeginInvoke(new Action(() =>
            {
                txtIncoming.Text += $"[Picture from {pic.from}] {pic.description}\r\n";
                try
                {
                    pictureBox1.Image = ImageConvert.ConvertBase64ToImage(pic.imageBase64);
                }
                catch { }
            }));
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (client == null || !client.IsConnected) return;
            if (string.IsNullOrWhiteSpace(currentUser)) return;
            if (chkPrivate.Checked && lstUsers.SelectedItem != null)
            {
                await client.SendPrivate(txtMessage.Text, currentUser, lstUsers.SelectedItem.ToString());
            }
            else
            {
                await client.SendChat(txtMessage.Text, currentUser);
            }
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            client = new BackGroundClient(txtHost.Text, int.Parse(txtPort.Text));
            client.ReceiveHandlerEvent += Client_ReceiveHandlerEvent;
            client.UserListHandlerEvent += Client_UserListHandlerEvent;
            client.PictureHandlerEvent += Client_PictureHandlerEvent;
            if (client.IsConnected)
            {
                txtIncoming.Text += "Client connected to server\r\n";
                currentUser = txtUser.Text;
                await client.SendConnect(currentUser);
            }
            else
                txtIncoming.Text += "Client not connected to server\r\n";
        }

        private async void btnSendPic_Click(object sender, EventArgs e)
        {
            if (client == null || !client.IsConnected) return;
            string file = txtPicturePath.Text;
            if (!File.Exists(file)) { MessageBox.Show("File not found"); return; }
            string picString = ImageConvert.ConvertImageToBase64(file);
            await client.SendPicture(picString, currentUser, Path.GetFileName(file));
        }
    }
}
