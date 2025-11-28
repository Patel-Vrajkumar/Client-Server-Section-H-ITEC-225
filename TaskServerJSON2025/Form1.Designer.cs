namespace TaskServerJSON2025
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
            btnStart = new Button();
            listBox1 = new ListBox();
            pictureBox1 = new PictureBox();
            btnSendServerPic = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(34, 27);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(223, 23);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start Server";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(34, 56);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(379, 259);
            listBox1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(419, 56);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // btnSendServerPic
            // 
            btnSendServerPic.Location = new Point(419, 27);
            btnSendServerPic.Name = "btnSendServerPic";
            btnSendServerPic.Size = new Size(200, 23);
            btnSendServerPic.TabIndex = 3;
            btnSendServerPic.Text = "Broadcast Picture...";
            btnSendServerPic.UseVisualStyleBackColor = true;
            btnSendServerPic.Click += btnSendServerPic_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSendServerPic);
            Controls.Add(pictureBox1);
            Controls.Add(listBox1);
            Controls.Add(btnStart);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnStart;
        private ListBox listBox1;
        private PictureBox pictureBox1;
        private Button btnSendServerPic;
    }
}
