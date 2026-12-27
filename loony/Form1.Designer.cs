namespace loony
{
    partial class MainWindow
    {
        private System.ComponentModel.IContainer components = null;

        private Panel topPanel;
        private Label titleLabel;
        private Button btnClose;
        private Button btnMinimize;
        private Panel accentLine;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
            topPanel = new Panel();
            accentLine = new Panel();
            btnMinimize = new Button();
            btnClose = new Button();
            titleLabel = new Label();
            pictureBox1 = new PictureBox();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.FromArgb(18, 12, 28);
            topPanel.Controls.Add(accentLine);
            topPanel.Controls.Add(btnMinimize);
            topPanel.Controls.Add(btnClose);
            topPanel.Controls.Add(titleLabel);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(1, 1);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(1494, 40);
            topPanel.TabIndex = 0;
            // 
            // accentLine
            // 
            accentLine.BackColor = Color.FromArgb(157, 0, 255);
            accentLine.Dock = DockStyle.Bottom;
            accentLine.Location = new Point(0, 38);
            accentLine.Name = "accentLine";
            accentLine.Size = new Size(1404, 2);
            accentLine.TabIndex = 3;
            // 
            // btnMinimize
            // 
            btnMinimize.BackColor = Color.Transparent;
            btnMinimize.Cursor = Cursors.Hand;
            btnMinimize.Dock = DockStyle.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 25, 75);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMinimize.ForeColor = Color.FromArgb(190, 120, 255);
            btnMinimize.Location = new Point(1404, 0);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(45, 40);
            btnMinimize.TabIndex = 2;
            btnMinimize.Text = "—";
            btnMinimize.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Transparent;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 20, 70);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(190, 120, 255);
            btnClose.Location = new Point(1449, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(45, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(215, 160, 255);
            titleLabel.Location = new Point(15, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(60, 20);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "LOONY";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.loony;
            pictureBox1.Location = new Point(16, 47);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(476, 333);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 8, 18);
            ClientSize = new Size(1496, 732);
            Controls.Add(pictureBox1);
            Controls.Add(topPanel);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainWindow";
            Padding = new Padding(1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loony";
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
    }
}
