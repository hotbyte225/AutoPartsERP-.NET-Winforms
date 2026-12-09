namespace AutoPartsERP
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            username = new AntdUI.Input();
            password = new AntdUI.Input();
            checkbox1 = new AntdUI.Checkbox();
            button1 = new AntdUI.Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-1, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(803, 605);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(837, 79);
            label1.Name = "label1";
            label1.Size = new Size(217, 40);
            label1.TabIndex = 1;
            label1.Text = "Welcome Back";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(837, 129);
            label2.Name = "label2";
            label2.Size = new Size(161, 21);
            label2.TabIndex = 2;
            label2.Text = "Login to your account";
            // 
            // username
            // 
            username.Font = new Font("Segoe UI", 12F);
            username.IconRatio = 1F;
            username.Location = new Point(837, 186);
            username.Name = "username";
            username.PlaceholderText = "Username or Email";
            username.Prefix = (Image)resources.GetObject("username.Prefix");
            username.Size = new Size(354, 45);
            username.TabIndex = 3;
            // 
            // password
            // 
            password.Font = new Font("Segoe UI", 12F);
            password.IconRatio = 1F;
            password.Location = new Point(837, 237);
            password.Name = "password";
            password.PlaceholderText = "Password";
            password.Prefix = (Image)resources.GetObject("password.Prefix");
            password.Size = new Size(354, 45);
            password.TabIndex = 4;
            // 
            // checkbox1
            // 
            checkbox1.Font = new Font("Segoe UI", 12F);
            checkbox1.Location = new Point(837, 288);
            checkbox1.Name = "checkbox1";
            checkbox1.Size = new Size(161, 23);
            checkbox1.TabIndex = 5;
            checkbox1.Text = "Remember Me";
            // 
            // button1
            // 
            button1.BackExtend = "";
            button1.DefaultBack = Color.FromArgb(36, 120, 243);
            button1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(220, 230, 242);
            button1.Location = new Point(880, 357);
            button1.Name = "button1";
            button1.Size = new Size(269, 43);
            button1.TabIndex = 6;
            button1.Text = "Login";
            button1.Click += button1_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1241, 603);
            Controls.Add(button1);
            Controls.Add(checkbox1);
            Controls.Add(password);
            Controls.Add(username);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "Login";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private AntdUI.Input username;
        private AntdUI.Input password;
        private AntdUI.Checkbox checkbox1;
        private AntdUI.Button button1;
    }
}
