namespace TaskClientJSON2025
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSend = new Button();
            txtIncoming = new TextBox();
            btnConnect = new Button();
            btnSendPic = new Button();
            txtHost = new TextBox();
            txtPort = new TextBox();
            txtUser = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtMessage = new TextBox();
            lstUsers = new ListBox();
            chkPrivate = new CheckBox();
            txtPicturePath = new TextBox();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Location = new Point(260, 130);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(202, 23);
            btnSend.TabIndex = 0;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // txtIncoming
            // 
            txtIncoming.Location = new Point(29, 220);
            txtIncoming.Multiline = true;
            txtIncoming.Name = "txtIncoming";
            txtIncoming.Size = new Size(433, 218);
            txtIncoming.TabIndex = 1;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(260, 18);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(202, 23);
            btnConnect.TabIndex = 2;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnSendPic
            // 
            btnSendPic.Location = new Point(260, 159);
            btnSendPic.Name = "btnSendPic";
            btnSendPic.Size = new Size(202, 23);
            btnSendPic.TabIndex = 3;
            btnSendPic.Text = "Send Picture";
            btnSendPic.UseVisualStyleBackColor = true;
            btnSendPic.Click += btnSendPic_Click;
            // 
            // txtHost
            // 
            txtHost.Location = new Point(82, 18);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(100, 23);
            txtHost.TabIndex = 4;
            txtHost.Text = "127.0.0.1";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(82, 47);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(100, 23);
            txtPort.TabIndex = 5;
            txtPort.Text = "11000";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(82, 76);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(100, 23);
            txtUser.TabIndex = 6;
            txtUser.Text = "User1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 21);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 7;
            label1.Text = "Host";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 50);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 8;
            label2.Text = "Port";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 79);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 9;
            label3.Text = "Username";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(260, 101);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(202, 23);
            txtMessage.TabIndex = 10;
            // 
            // lstUsers
            // 
            lstUsers.FormattingEnabled = true;
            lstUsers.ItemHeight = 15;
            lstUsers.Location = new Point(490, 18);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(161, 184);
            lstUsers.TabIndex = 11;
            // 
            // chkPrivate
            // 
            chkPrivate.AutoSize = true;
            chkPrivate.Location = new Point(260, 188);
            chkPrivate.Name = "chkPrivate";
            chkPrivate.Size = new Size(128, 19);
            chkPrivate.TabIndex = 12;
            chkPrivate.Text = "Private (select user)";
            chkPrivate.UseVisualStyleBackColor = true;
            // 
            // txtPicturePath
            // 
            txtPicturePath.Location = new Point(82, 105);
            txtPicturePath.Name = "txtPicturePath";
            txtPicturePath.Size = new Size(100, 23);
            txtPicturePath.TabIndex = 13;
            txtPicturePath.Text = "character.png";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 108);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 14;
            label4.Text = "Image";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(490, 220);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(161, 130);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(txtPicturePath);
            Controls.Add(chkPrivate);
            Controls.Add(lstUsers);
            Controls.Add(txtMessage);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtUser);
            Controls.Add(txtPort);
            Controls.Add(txtHost);
            Controls.Add(btnSendPic);
            Controls.Add(btnConnect);
            Controls.Add(txtIncoming);
            Controls.Add(btnSend);
            Name = "Form1";
            Text = "Chat Client";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private TextBox txtIncoming;
        private Button btnConnect;
        private Button btnSendPic;
        private TextBox txtHost;
        private TextBox txtPort;
        private TextBox txtUser;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtMessage;
        private ListBox lstUsers;
        private CheckBox chkPrivate;
        private TextBox txtPicturePath;
        private Label label4;
        private PictureBox pictureBox1;
    }
}
