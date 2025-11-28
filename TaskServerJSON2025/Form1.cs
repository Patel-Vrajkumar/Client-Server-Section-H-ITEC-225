namespace TaskServerJSON2025
{
    public partial class Form1 : Form
    {
        private BackGroundServer server;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            server = new BackGroundServer(11000);
            server.NewConnectionEvent += Server_NewConnectionEvent;
            server.NewMessageEvent += Server_NewMessageEvent;
            server.NewPictureEvent += Server_NewPictureEvent;
            _ = server.Start();
            listBox1.Items.Add("Server Started");
        }

        private void Server_NewPictureEvent(Image img)
        {
            this.BeginInvoke(new Action(() =>
            {
                pictureBox1.Image = img;
            }));
        }

        private void Server_NewMessageEvent(string msg)
        {
            this.BeginInvoke(new Action(() =>
            {
                listBox1.Items.Add($"Message={msg}");
            }));
        }
        private void Server_NewConnectionEvent(string msg)
        {
            this.BeginInvoke(new Action(() =>
            {
                listBox1.Items.Add($"Connection={msg}");
            }));
        }

        private void btnSendServerPic_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using var img = Image.FromFile(ofd.FileName);
                    pictureBox1.Image = (Image)img.Clone();
                    BackGroundServer.BroadcastPictureFromServer(img, Path.GetFileName(ofd.FileName));
                    listBox1.Items.Add($"Broadcasted image: {ofd.FileName}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error broadcasting image");
                }
            }
        }
    }
}
