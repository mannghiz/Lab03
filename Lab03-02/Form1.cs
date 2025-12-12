using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        // --- PHẦN 1: KHAI BÁO BIẾN GIAO DIỆN ---
        private RichTextBox richTextBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem systemToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem closeToolStripMenuItem;
        private ToolStripMenuItem địnhDạngToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1; // New
        private ToolStripButton toolStripButton2; // Save
        private ToolStripComboBox toolStripComboBox1; // Font
        private ToolStripComboBox toolStripComboBox2; // Size
        private ToolStripButton toolStripButton3; // Bold
        private ToolStripButton toolStripButton4; // Italic
        private ToolStripButton toolStripButton5; // Underline

        private string currentFilePath = "";

        // --- PHẦN 2: HÀM KHỞI TẠO (CONSTRUCTOR) ---
        public Form1()
        {
            InitializeComponent(); // Vẽ giao diện

            // KẾT NỐI SỰ KIỆN
            this.Load += Form1_Load;
            this.newToolStripMenuItem.Click += New_Click;
            this.toolStripButton1.Click += New_Click;
            this.saveToolStripMenuItem.Click += Save_Click;
            this.toolStripButton2.Click += Save_Click;
            this.openToolStripMenuItem.Click += Open_Click;
            this.closeToolStripMenuItem.Click += (s, e) => this.Close();

            // Toolbar định dạng nhanh
            this.toolStripButton3.Click += (s, e) => ToggleFontStyle(FontStyle.Bold);
            this.toolStripButton4.Click += (s, e) => ToggleFontStyle(FontStyle.Italic);
            this.toolStripButton5.Click += (s, e) => ToggleFontStyle(FontStyle.Underline);
            this.toolStripComboBox1.SelectedIndexChanged += cboFont_SelectedIndexChanged;
            this.toolStripComboBox2.SelectedIndexChanged += cboSize_SelectedIndexChanged;

            // ============================================================
            // THÊM TÍNH NĂNG FONT DIALOG (THEO YÊU CẦU CỦA BẠN)
            // ============================================================
            ToolStripMenuItem fontItem = new ToolStripMenuItem("Định dạng Font...");
            fontItem.Click += FormatFont_Click; // Kết nối hàm xử lý FontDialog
            // Thêm vào đầu danh sách menu Định dạng
            this.địnhDạngToolStripMenuItem.DropDownItems.Insert(0, fontItem);


            // --- MENU TÔ MÀU ---
            ToolStripMenuItem colorItem = new ToolStripMenuItem("Tô màu...");
            colorItem.Click += Color_Click;
            this.địnhDạngToolStripMenuItem.DropDownItems.Add(colorItem);

            // --- MENU CĂN LỀ ---
            ToolStripMenuItem alignMenu = new ToolStripMenuItem("Căn lề");
            ToolStripMenuItem alignLeft = new ToolStripMenuItem("Trái (Left)");
            alignLeft.Click += AlignLeft_Click;
            ToolStripMenuItem alignCenter = new ToolStripMenuItem("Giữa (Center)");
            alignCenter.Click += AlignCenter_Click;
            ToolStripMenuItem alignRight = new ToolStripMenuItem("Phải (Right)");
            alignRight.Click += AlignRight_Click;

            alignMenu.DropDownItems.Add(alignLeft);
            alignMenu.DropDownItems.Add(alignCenter);
            alignMenu.DropDownItems.Add(alignRight);
            this.địnhDạngToolStripMenuItem.DropDownItems.Add(alignMenu);

            // --- MENU CHÈN ẢNH ---
            ToolStripMenuItem insertImageMenu = new ToolStripMenuItem("Chèn hình ảnh...");
            insertImageMenu.Click += InsertImage_Click;
            this.địnhDạngToolStripMenuItem.DropDownItems.Add(insertImageMenu);
        }

        // --- PHẦN 3: CÁC HÀM XỬ LÝ LOGIC ---

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFont();
            LoadSize();
            toolStripComboBox1.SelectedItem = "Tahoma";
            toolStripComboBox2.SelectedItem = 14;
            richTextBox1.Font = new Font("Tahoma", 14, FontStyle.Regular);
        }

        // ====> ĐÂY LÀ HÀM XỬ LÝ FONT DIALOG BẠN VỪA YÊU CẦU <====
        private void FormatFont_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();

            // Cho phép chọn màu trong hộp thoại Font luôn
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            // Lấy font và màu hiện tại của đoạn văn đang chọn để hiển thị lên Dialog
            if (richTextBox1.SelectionFont != null)
            {
                fontDlg.Font = richTextBox1.SelectionFont;
            }
            fontDlg.Color = richTextBox1.SelectionColor;

            // Hiển thị hộp thoại, nếu người dùng ấn OK
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.SelectionFont = fontDlg.Font;
                richTextBox1.SelectionColor = fontDlg.Color;
            }
        }

        // --- CÁC HÀM CŨ ---
        private void LoadFont()
        {
            InstalledFontCollection installedFontCollection = new InstalledFontCollection();
            foreach (FontFamily font in installedFontCollection.Families)
            {
                toolStripComboBox1.Items.Add(font.Name);
            }
        }

        private void LoadSize()
        {
            int[] sizeValues = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int size in sizeValues)
            {
                toolStripComboBox2.Items.Add(size);
            }
        }

        private void New_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            currentFilePath = "";
            richTextBox1.Font = new Font("Tahoma", 14, FontStyle.Regular);
            toolStripComboBox1.SelectedItem = "Tahoma";
            toolStripComboBox2.SelectedItem = 14;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "RichText files (*.rtf)|*.rtf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog.FileName;
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu thành công!");
                }
            }
            else
            {
                try
                {
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Lưu thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void Open_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt)|*.txt|RichText files (*.rtf)|*.rtf";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog.FileName;
                try
                {
                    if (Path.GetExtension(currentFilePath).ToLower().Equals(".txt"))
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    else
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi mở file: " + ex.Message);
                }
            }
        }

        private void ToggleFontStyle(FontStyle style)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newStyle;
                if (currentFont.Style.HasFlag(style))
                    newStyle = currentFont.Style & ~style;
                else
                    newStyle = currentFont.Style | style;

                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void cboFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null && toolStripComboBox1.SelectedItem != null)
            {
                string fontName = toolStripComboBox1.SelectedItem.ToString();
                Font currentFont = richTextBox1.SelectionFont;
                richTextBox1.SelectionFont = new Font(fontName, currentFont.Size, currentFont.Style);
            }
        }

        private void cboSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null && toolStripComboBox2.SelectedItem != null)
            {
                float newSize = float.Parse(toolStripComboBox2.SelectedItem.ToString());
                Font currentFont = richTextBox1.SelectionFont;
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);
            }
        }

        private void Color_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionColor = colorDialog.Color;
            }
        }

        private void AlignLeft_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void AlignCenter_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void AlignRight_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void InsertImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog.Title = "Chọn hình ảnh để chèn";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Image img = Image.FromFile(openFileDialog.FileName);
                    Clipboard.SetImage(img);
                    richTextBox1.Paste();
                    Clipboard.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể chèn ảnh này. Lỗi: " + ex.Message);
                }
            }
        }

        // --- PHẦN 4: HÀM VẼ GIAO DIỆN (GIỮ NGUYÊN) ---
        private void InitializeComponent()
        {
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.systemToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.địnhDạngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripComboBox2 = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton5 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox1.Location = new System.Drawing.Point(0, 49);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(1057, 400);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.systemToolStripMenuItem,
            this.địnhDạngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1057, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // systemToolStripMenuItem
            // 
            this.systemToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newToolStripMenuItem,
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.closeToolStripMenuItem});
            this.systemToolStripMenuItem.Name = "systemToolStripMenuItem";
            this.systemToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.systemToolStripMenuItem.Text = "System";
            // 
            // newToolStripMenuItem
            // 
            this.newToolStripMenuItem.Name = "newToolStripMenuItem";
            this.newToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.newToolStripMenuItem.Text = "New";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.openToolStripMenuItem.Text = "Open";
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.saveToolStripMenuItem.Text = "Save";
            // 
            // closeToolStripMenuItem
            // 
            this.closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            this.closeToolStripMenuItem.Size = new System.Drawing.Size(103, 22);
            this.closeToolStripMenuItem.Text = "Close";
            // 
            // địnhDạngToolStripMenuItem
            // 
            this.địnhDạngToolStripMenuItem.Name = "địnhDạngToolStripMenuItem";
            this.địnhDạngToolStripMenuItem.Size = new System.Drawing.Size(74, 20);
            this.địnhDạngToolStripMenuItem.Text = "Định dạng";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripComboBox1,
            this.toolStripComboBox2,
            this.toolStripButton3,
            this.toolStripButton4,
            this.toolStripButton5});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1057, 25);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton2.Image = global::Lab03_02.Properties.Resources.saveicon;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(35, 22);
            this.toolStripButton2.Text = "Save";
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(121, 25);
            // 
            // toolStripComboBox2
            // 
            this.toolStripComboBox2.Name = "toolStripComboBox2";
            this.toolStripComboBox2.Size = new System.Drawing.Size(121, 25);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton3.Text = "B";
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton4.Text = "I";
            // 
            // toolStripButton5
            // 
            this.toolStripButton5.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Underline);
            this.toolStripButton5.Name = "toolStripButton5";
            this.toolStripButton5.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton5.Text = "U";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButton1.Image = global::Lab03_02.Properties.Resources.newicon1;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(35, 22);
            this.toolStripButton1.Text = "New";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1057, 449);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Soạn thảo văn bản";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}