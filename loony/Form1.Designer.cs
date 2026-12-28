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
            AutoLoadCheckBox = new LoonyCheckBox();
            AutoLoadControl = new LoonyTabControl();
            Allow_All = new TabPage();
            All_ListBox = new LoonyListBox();
            Allow_Nobody = new TabPage();
            Nobody_ListBox = new LoonyListBox();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            AutoLoadControl.SuspendLayout();
            Allow_All.SuspendLayout();
            Allow_Nobody.SuspendLayout();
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
            // AutoLoadCheckBox
            // 
            AutoLoadCheckBox.AutoSize = true;
            AutoLoadCheckBox.BackColor = Color.Transparent;
            AutoLoadCheckBox.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            AutoLoadCheckBox.ForeColor = Color.FromArgb(215, 160, 255);
            AutoLoadCheckBox.Location = new Point(16, 386);
            AutoLoadCheckBox.Name = "AutoLoadCheckBox";
            AutoLoadCheckBox.Size = new Size(166, 43);
            AutoLoadCheckBox.TabIndex = 3;
            AutoLoadCheckBox.Text = "AutoLoad";
            AutoLoadCheckBox.UseVisualStyleBackColor = false;
            AutoLoadCheckBox.CheckedChanged += AutoLoadCheckBox_CheckedChanged;
            // 
            // AutoLoadControl
            // 
            AutoLoadControl.Controls.Add(Allow_All);
            AutoLoadControl.Controls.Add(Allow_Nobody);
            AutoLoadControl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            AutoLoadControl.ItemSize = new Size(130, 38);
            AutoLoadControl.Location = new Point(498, 47);
            AutoLoadControl.Name = "AutoLoadControl";
            AutoLoadControl.Padding = new Point(12, 4);
            AutoLoadControl.SelectedIndex = 0;
            AutoLoadControl.Size = new Size(978, 662);
            AutoLoadControl.SizeMode = TabSizeMode.Fixed;
            AutoLoadControl.TabIndex = 4;
            // 
            // Allow_All
            // 
            Allow_All.BackColor = Color.FromArgb(11, 8, 18);
            Allow_All.Controls.Add(All_ListBox);
            Allow_All.ForeColor = Color.FromArgb(215, 160, 255);
            Allow_All.Location = new Point(0, 40);
            Allow_All.Name = "Allow_All";
            Allow_All.Padding = new Padding(3);
            Allow_All.Size = new Size(978, 622);
            Allow_All.TabIndex = 0;
            Allow_All.Text = "Allow all except...";
            // 
            // All_ListBox
            // 
            All_ListBox.BackColor = Color.FromArgb(18, 12, 28);
            All_ListBox.BorderStyle = BorderStyle.None;
            All_ListBox.DrawMode = DrawMode.OwnerDrawFixed;
            All_ListBox.Font = new Font("Segoe UI", 9.5F);
            All_ListBox.ForeColor = Color.FromArgb(215, 160, 255);
            All_ListBox.FormattingEnabled = true;
            All_ListBox.IntegralHeight = false;
            All_ListBox.ItemHeight = 32;
            All_ListBox.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6" });
            All_ListBox.Location = new Point(6, 6);
            All_ListBox.Name = "All_ListBox";
            All_ListBox.Size = new Size(512, 610);
            All_ListBox.TabIndex = 0;
            // 
            // Allow_Nobody
            // 
            Allow_Nobody.BackColor = Color.FromArgb(11, 8, 18);
            Allow_Nobody.Controls.Add(Nobody_ListBox);
            Allow_Nobody.ForeColor = Color.FromArgb(215, 160, 255);
            Allow_Nobody.Location = new Point(0, 40);
            Allow_Nobody.Name = "Allow_Nobody";
            Allow_Nobody.Padding = new Padding(3);
            Allow_Nobody.Size = new Size(978, 622);
            Allow_Nobody.TabIndex = 1;
            Allow_Nobody.Text = "Prohibit everyone except...";
            // 
            // Nobody_ListBox
            // 
            Nobody_ListBox.BackColor = Color.FromArgb(18, 12, 28);
            Nobody_ListBox.BorderStyle = BorderStyle.None;
            Nobody_ListBox.DrawMode = DrawMode.OwnerDrawFixed;
            Nobody_ListBox.Font = new Font("Segoe UI", 9.5F);
            Nobody_ListBox.ForeColor = Color.FromArgb(215, 160, 255);
            Nobody_ListBox.FormattingEnabled = true;
            Nobody_ListBox.IntegralHeight = false;
            Nobody_ListBox.ItemHeight = 32;
            Nobody_ListBox.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6" });
            Nobody_ListBox.Location = new Point(6, 6);
            Nobody_ListBox.Name = "Nobody_ListBox";
            Nobody_ListBox.Size = new Size(512, 610);
            Nobody_ListBox.TabIndex = 1;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 8, 18);
            ClientSize = new Size(1496, 732);
            Controls.Add(AutoLoadControl);
            Controls.Add(AutoLoadCheckBox);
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
            AutoLoadControl.ResumeLayout(false);
            Allow_All.ResumeLayout(false);
            Allow_Nobody.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private LoonyCheckBox AutoLoadCheckBox;
        private LoonyTabControl AutoLoadControl;
        private TabPage Allow_All;
        private TabPage Allow_Nobody;
        private LoonyListBox All_ListBox;
        private LoonyListBox Nobody_ListBox;
    }
}
