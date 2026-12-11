namespace AutoPartsERP
{
    partial class Home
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
            AntdUI.MenuItem menuItem1 = new AntdUI.MenuItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            AntdUI.MenuItem menuItem2 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem3 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem4 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem5 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem6 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem7 = new AntdUI.MenuItem();
            contentPanel = new Panel();
            panel1 = new Panel();
            menu1 = new AntdUI.Menu();
            pictureBox1 = new PictureBox();
            input1 = new AntdUI.Input();
            tableLayoutPanel1 = new TableLayoutPanel();
            homePanel = new TableLayoutPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            homePanel.SuspendLayout();
            SuspendLayout();
            // 
            // contentPanel
            // 
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(3, 57);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(906, 800);
            contentPanel.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(menu1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(162, 860);
            panel1.TabIndex = 9;
            // 
            // menu1
            // 
            menu1.BackActive = Color.FromArgb(22, 119, 255);
            menu1.BackColor = Color.White;
            menu1.Dock = DockStyle.Fill;
            menu1.ForeActive = Color.White;
            menu1.ForeColor = Color.FromArgb(23, 32, 51);
            menu1.IconRatio = 1.4F;
            menuItem1.BadgeBack = Color.FromArgb(22, 119, 255);
            menuItem1.Font = new Font("Segoe UI", 12F);
            menuItem1.Icon = (Image)resources.GetObject("menuItem1.Icon");
            menuItem1.ID = "dashboard";
            menuItem1.Text = "Dashboard";
            menuItem2.Font = new Font("Segoe UI", 12F);
            menuItem2.Icon = (Image)resources.GetObject("menuItem2.Icon");
            menuItem2.ID = "products";
            menuItem2.Text = "Products";
            menuItem3.Font = new Font("Segoe UI", 12F);
            menuItem3.Icon = (Image)resources.GetObject("menuItem3.Icon");
            menuItem3.ID = "customers";
            menuItem3.Text = "Customers";
            menuItem4.Font = new Font("Segoe UI", 12F);
            menuItem4.Icon = (Image)resources.GetObject("menuItem4.Icon");
            menuItem4.ID = "sales";
            menuItem4.Text = "Sales";
            menuItem5.Font = new Font("Segoe UI", 12F);
            menuItem5.Icon = (Image)resources.GetObject("menuItem5.Icon");
            menuItem5.ID = "werehouse";
            menuItem5.Text = "Werehouse";
            menuItem6.Font = new Font("Segoe UI", 12F);
            menuItem6.Icon = (Image)resources.GetObject("menuItem6.Icon");
            menuItem6.ID = "reports";
            menuItem6.Text = "Reports";
            menuItem7.Font = new Font("Segoe UI", 12F);
            menuItem7.Icon = (Image)resources.GetObject("menuItem7.Icon");
            menuItem7.ID = "settings";
            menuItem7.Text = "Settings";
            menu1.Items.Add(menuItem1);
            menu1.Items.Add(menuItem2);
            menu1.Items.Add(menuItem3);
            menu1.Items.Add(menuItem4);
            menu1.Items.Add(menuItem5);
            menu1.Items.Add(menuItem6);
            menu1.Items.Add(menuItem7);
            menu1.Location = new Point(0, 96);
            menu1.Name = "menu1";
            menu1.Size = new Size(162, 764);
            menu1.TabIndex = 2;
            menu1.Text = "menu1";
            menu1.SelectChanged += menu1_SelectChanged_1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(162, 96);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // input1
            // 
            input1.Font = new Font("Segoe UI", 10F);
            input1.IconRatio = 1F;
            input1.Location = new Point(3, 3);
            input1.Name = "input1";
            input1.PlaceholderText = "Search products...";
            input1.Prefix = (Image)resources.GetObject("input1.Prefix");
            input1.Size = new Size(409, 48);
            input1.TabIndex = 11;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.5462189F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84.45378F));
            tableLayoutPanel1.Controls.Add(homePanel, 1, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1086, 866);
            tableLayoutPanel1.TabIndex = 16;
            // 
            // homePanel
            // 
            homePanel.ColumnCount = 1;
            homePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19.8813076F));
            homePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80.11869F));
            homePanel.Controls.Add(contentPanel, 0, 1);
            homePanel.Controls.Add(input1, 0, 0);
            homePanel.Dock = DockStyle.Fill;
            homePanel.Location = new Point(171, 3);
            homePanel.Name = "homePanel";
            homePanel.RowCount = 2;
            homePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            homePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 806F));
            homePanel.Size = new Size(912, 860);
            homePanel.TabIndex = 16;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 866);
            Controls.Add(tableLayoutPanel1);
            Name = "Home";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            homePanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel contentPanel;
        private Panel panel1;
        private AntdUI.Menu menu1;
        private PictureBox pictureBox1;
        private AntdUI.Input input1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel homePanel;
    }
}
