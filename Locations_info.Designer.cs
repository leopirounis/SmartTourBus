namespace SmartTourBus
{
    partial class Locations_info
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnBack = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            Map_Viewer1 = new Microsoft.Web.WebView2.WinForms.WebView2();
            textBox1 = new TextBox();
            tabPage2 = new TabPage();
            mapViewer2 = new Microsoft.Web.WebView2.WinForms.WebView2();
            textBox2 = new TextBox();
            tabPage3 = new TabPage();
            mapViewr3 = new Microsoft.Web.WebView2.WinForms.WebView2();
            textBox3 = new TextBox();
            tabPage4 = new TabPage();
            mapViewer4 = new Microsoft.Web.WebView2.WinForms.WebView2();
            textBox4 = new TextBox();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Map_Viewer1).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mapViewer2).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mapViewr3).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)mapViewer4).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = Properties.Resources.bare_tablet;
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(tabControl1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2, 2, 2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(554, 313);
            panel1.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(404, 252);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(134, 45);
            btnBack.TabIndex = 7;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(36, 19);
            tabControl1.Margin = new Padding(2, 2, 2, 2);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(481, 254);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Transparent;
            tabPage1.BackgroundImage = Properties.Resources.glass_background;
            tabPage1.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage1.Controls.Add(Map_Viewer1);
            tabPage1.Controls.Add(textBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(2, 2, 2, 2);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(2, 2, 2, 2);
            tabPage1.Size = new Size(473, 221);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            // 
            // Map_Viewer1
            // 
            Map_Viewer1.AllowExternalDrop = true;
            Map_Viewer1.CreationProperties = null;
            Map_Viewer1.DefaultBackgroundColor = Color.White;
            Map_Viewer1.Location = new Point(4, 4);
            Map_Viewer1.Margin = new Padding(2, 2, 2, 2);
            Map_Viewer1.Name = "Map_Viewer1";
            Map_Viewer1.Size = new Size(245, 213);
            Map_Viewer1.Source = new Uri("https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/16/25285/37087", UriKind.Absolute);
            Map_Viewer1.TabIndex = 1;
            Map_Viewer1.ZoomFactor = 1D;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.BackColor = SystemColors.Window;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(258, 25);
            textBox1.Margin = new Padding(2, 2, 2, 2);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(199, 167);
            textBox1.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackgroundImage = Properties.Resources.glass_background;
            tabPage2.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage2.Controls.Add(mapViewer2);
            tabPage2.Controls.Add(textBox2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(2, 2, 2, 2);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(2, 2, 2, 2);
            tabPage2.Size = new Size(473, 221);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // mapViewer2
            // 
            mapViewer2.AllowExternalDrop = true;
            mapViewer2.CreationProperties = null;
            mapViewer2.DefaultBackgroundColor = Color.White;
            mapViewer2.Location = new Point(12, 14);
            mapViewer2.Margin = new Padding(2, 2, 2, 2);
            mapViewer2.Name = "mapViewer2";
            mapViewer2.Size = new Size(232, 195);
            mapViewer2.Source = new Uri("https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/16/25285/37087", UriKind.Absolute);
            mapViewer2.TabIndex = 2;
            mapViewer2.ZoomFactor = 1D;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.Window;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Location = new Point(258, 25);
            textBox2.Margin = new Padding(2, 2, 2, 2);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.Size = new Size(195, 167);
            textBox2.TabIndex = 1;
            // 
            // tabPage3
            // 
            tabPage3.BackgroundImage = Properties.Resources.glass_background;
            tabPage3.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage3.Controls.Add(mapViewr3);
            tabPage3.Controls.Add(textBox3);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Margin = new Padding(2, 2, 2, 2);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(2, 2, 2, 2);
            tabPage3.Size = new Size(473, 221);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "tabPage3";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // mapViewr3
            // 
            mapViewr3.AllowExternalDrop = true;
            mapViewr3.CreationProperties = null;
            mapViewr3.DefaultBackgroundColor = Color.White;
            mapViewr3.Location = new Point(4, 12);
            mapViewr3.Margin = new Padding(2, 2, 2, 2);
            mapViewr3.Name = "mapViewr3";
            mapViewr3.Size = new Size(232, 195);
            mapViewr3.Source = new Uri("https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/16/25285/37087", UriKind.Absolute);
            mapViewr3.TabIndex = 2;
            mapViewr3.ZoomFactor = 1D;
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox3.BackColor = SystemColors.Window;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Location = new Point(258, 25);
            textBox3.Margin = new Padding(2, 2, 2, 2);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.ScrollBars = ScrollBars.Vertical;
            textBox3.Size = new Size(195, 167);
            textBox3.TabIndex = 1;
            // 
            // tabPage4
            // 
            tabPage4.BackgroundImage = Properties.Resources.glass_background;
            tabPage4.BackgroundImageLayout = ImageLayout.Stretch;
            tabPage4.Controls.Add(mapViewer4);
            tabPage4.Controls.Add(textBox4);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Margin = new Padding(2, 2, 2, 2);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(2, 2, 2, 2);
            tabPage4.Size = new Size(473, 221);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "tabPage4";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // mapViewer4
            // 
            mapViewer4.AllowExternalDrop = true;
            mapViewer4.CreationProperties = null;
            mapViewer4.DefaultBackgroundColor = Color.White;
            mapViewer4.Location = new Point(10, 11);
            mapViewer4.Margin = new Padding(2, 2, 2, 2);
            mapViewer4.Name = "mapViewer4";
            mapViewer4.Size = new Size(232, 195);
            mapViewer4.Source = new Uri("https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/16/25285/37087", UriKind.Absolute);
            mapViewer4.TabIndex = 2;
            mapViewer4.ZoomFactor = 1D;
            // 
            // textBox4
            // 
            textBox4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox4.BackColor = SystemColors.Window;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Location = new Point(258, 25);
            textBox4.Margin = new Padding(2, 2, 2, 2);
            textBox4.Multiline = true;
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.ScrollBars = ScrollBars.Vertical;
            textBox4.Size = new Size(195, 167);
            textBox4.TabIndex = 1;
            // 
            // Locations_info
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(554, 313);
            Controls.Add(panel1);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Locations_info";
            Text = "Locations Information";
            panel1.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Map_Viewer1).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)mapViewer2).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)mapViewr3).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)mapViewer4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TextBox textBox1;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Microsoft.Web.WebView2.WinForms.WebView2 Map_Viewer1;
        private Microsoft.Web.WebView2.WinForms.WebView2 mapViewer2;
        private Microsoft.Web.WebView2.WinForms.WebView2 mapViewr3;
        private Microsoft.Web.WebView2.WinForms.WebView2 mapViewer4;
        private Button btnBack;
    }
}