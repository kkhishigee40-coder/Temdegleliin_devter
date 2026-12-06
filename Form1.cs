using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Temdegleliin_devter
{
    public partial class Form1 : Form
    {
        private int count = 1;

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;

            miNew.Click += miNew_Click;
            miOpen.Click += miOpen_Click;
            miSave.Click += miSave_Click;
            miPrint.Click += miPrint_Click;
            miExit.Click += miExit_Click;

            miCut.Click += miCut_Click;
            miCopy.Click += miCopy_Click;
            miPaste.Click += miPaste_Click;
            miUndo.Click += miUndo_Click;
            miRedo.Click += miRedo_Click;
            miFind.Click += miFind_Click;

            miFont.Click += miFont_Click;
            miColor.Click += miColor_Click;
            miWordWrap.Click += miWordWrap_Click;
            miStatusBar.Click += miStatusBar_Click;

            miGoogle.Click += (s, e) => OpenUrl("https://www.google.com");
            miMuis.Click += (s, e) => OpenUrl("https://www.msue.edu.mn");
            miYoutube.Click += (s, e) => OpenUrl("https://www.youtube.com");

            miCloseTab.Click += miCloseTab_Click;
            miCloseAll.Click += (s, e) => tabControl1.TabPages.Clear();

            miAbout.Click += miAbout_Click;

            miDateTime.Click += miDateTime_Click;
            miSelectAll.Click += (s, e) => Current?.SelectAll();
            miClear.Click += miClear_Click;
            miWordCount.Click += miWordCount_Click;
            miZoomIn.Click += miZoomIn_Click;
            miZoomOut.Click += miZoomOut_Click;

            tbNew.Click += miNew_Click;
            tbOpen.Click += miOpen_Click;
            tbSave.Click += miSave_Click;
            tbSaveAll.Click += tbSaveAll_Click;
            tbPrint.Click += miPrint_Click;
            tbCut.Click += miCut_Click;
            tbCopy.Click += miCopy_Click;
            tbPaste.Click += miPaste_Click;
            tbUndo.Click += miUndo_Click;
            tbRedo.Click += miRedo_Click;
            tbFind.Click += miFind_Click;
            tbNext.Click += tbNext_Click;
            tbImage.Click += tbImage_Click;

            tabControl1.SelectedIndexChanged += (s, e) => UpdateStatus();

            ToolStripButton tbInfo = new ToolStripButton();
            tbInfo.Text = "Миний мэдээлэл";
            tbInfo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tbInfo.Alignment = ToolStripItemAlignment.Right;
            tbInfo.Click += miAbout_Click;
            toolStrip1.Items.Add(tbInfo);
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if (tabControl1.TabCount == 0)
            {
                NewTab();
            }
        }

        private RichTextBox? Current
        {
            get
            {
                TabPage? tab = tabControl1.SelectedTab;
                if (tab == null || tab.Controls.Count == 0) return null;
                return tab.Controls[0] as RichTextBox;
            }
        }

        private void NewTab(string? title = null)
        {
            TabPage tab = new TabPage(title ?? ("Тэмдэглэл" + count++));
            RichTextBox rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12)
            };
            rtb.TextChanged += (s, e) =>
            {
                if (!tab.Text.EndsWith("*")) tab.Text += "*";
            };
            rtb.SelectionChanged += (s, e) => UpdateStatus();
            tab.Controls.Add(rtb);
            tabControl1.TabPages.Add(tab);
            tabControl1.SelectedTab = tab;
        }

        private void UpdateStatus()
        {
            RichTextBox? r = Current;
            if (r == null)
            {
                lblMor.Text = "Мөр: 1";
                lblBagana.Text = "Багана: 1";
                lblLine.Text = "Line : 1";
                return;
            }
            int idx = r.SelectionStart;
            int line = r.GetLineFromCharIndex(idx);
            int col = idx - r.GetFirstCharIndexFromLine(line);
            lblMor.Text = "Мөр: " + (line + 1);
            lblBagana.Text = "Багана: " + (col + 1);
            lblLine.Text = "Line : " + (line + 1);
        }

        private void miNew_Click(object? sender, EventArgs e)
        {
            NewTab();
        }

        private void miOpen_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dlg = new OpenFileDialog { Filter = "Text|*.txt|All|*.*" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            NewTab(Path.GetFileName(dlg.FileName));
            RichTextBox? rtb = Current;
            TabPage? tab = tabControl1.SelectedTab;
            if (rtb == null || tab == null) return;

            rtb.Text = File.ReadAllText(dlg.FileName, Encoding.UTF8);
            tab.Text = Path.GetFileName(dlg.FileName);
            tab.Tag = dlg.FileName;
        }

        private void SaveTab(TabPage tab)
        {
            RichTextBox? rtb = tab.Controls.Count > 0 ? tab.Controls[0] as RichTextBox : null;
            if (rtb == null) return;

            string? path = tab.Tag as string;
            if (string.IsNullOrEmpty(path))
            {
                using SaveFileDialog dlg = new SaveFileDialog
                {
                    Filter = "Text|*.txt",
                    FileName = tab.Text.TrimEnd('*')
                };
                if (dlg.ShowDialog() != DialogResult.OK) return;
                path = dlg.FileName;
            }
            File.WriteAllText(path, rtb.Text, Encoding.UTF8);
            tab.Tag = path;
            tab.Text = Path.GetFileName(path);
        }

        private void miSave_Click(object? sender, EventArgs e)
        {
            TabPage? tab = tabControl1.SelectedTab;
            if (tab != null) SaveTab(tab);
        }

        private void tbSaveAll_Click(object? sender, EventArgs e)
        {
            foreach (TabPage tab in tabControl1.TabPages)
            {
                SaveTab(tab);
            }
        }

        private void miPrint_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb == null) return;

            using System.Drawing.Printing.PrintDocument pd = new System.Drawing.Printing.PrintDocument();
            pd.PrintPage += (o, ev) =>
            {
                if (ev.Graphics != null)
                    ev.Graphics.DrawString(rtb.Text, rtb.Font, Brushes.Black, ev.MarginBounds);
            };
            using PrintDialog dlg = new PrintDialog { Document = pd };
            if (dlg.ShowDialog() == DialogResult.OK) pd.Print();
        }

        private void miExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void miCut_Click(object? sender, EventArgs e) { Current?.Cut(); }
        private void miCopy_Click(object? sender, EventArgs e) { Current?.Copy(); }
        private void miPaste_Click(object? sender, EventArgs e) { Current?.Paste(); }
        private void miUndo_Click(object? sender, EventArgs e) { Current?.Undo(); }
        private void miRedo_Click(object? sender, EventArgs e) { Current?.Redo(); }

        private void miFind_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb == null) return;

            string? text = AskText("Хайх", "Хайх үгээ оруулна уу:");
            if (string.IsNullOrEmpty(text)) return;

            int start = rtb.SelectionStart + rtb.SelectionLength;
            int idx = rtb.Find(text, start, RichTextBoxFinds.None);
            if (idx < 0 && start > 0)
                idx = rtb.Find(text, 0, RichTextBoxFinds.None);
            if (idx < 0)
                MessageBox.Show("Олдсонгүй");
            else
                rtb.Focus();
        }

        private string? AskText(string title, string prompt)
        {
            using Form f = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(340, 110)
            };
            Label lbl = new Label { Text = prompt, Left = 12, Top = 12, Width = 316 };
            TextBox tb = new TextBox { Left = 12, Top = 38, Width = 316 };
            Button ok = new Button { Text = "OK", Left = 172, Top = 72, Width = 75, DialogResult = DialogResult.OK };
            Button cancel = new Button { Text = "Cancel", Left = 253, Top = 72, Width = 75, DialogResult = DialogResult.Cancel };
            f.Controls.Add(lbl);
            f.Controls.Add(tb);
            f.Controls.Add(ok);
            f.Controls.Add(cancel);
            f.AcceptButton = ok;
            f.CancelButton = cancel;
            return f.ShowDialog(this) == DialogResult.OK ? tb.Text : null;
        }

        private void miFont_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb == null) return;
            using FontDialog dlg = new FontDialog { Font = rtb.Font };
            if (dlg.ShowDialog() == DialogResult.OK) rtb.Font = dlg.Font;
        }

        private void miColor_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb == null) return;
            using ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK) rtb.ForeColor = dlg.Color;
        }

        private void miWordWrap_Click(object? sender, EventArgs e)
        {
            miWordWrap.Checked = !miWordWrap.Checked;
            RichTextBox? rtb = Current;
            if (rtb != null) rtb.WordWrap = miWordWrap.Checked;
        }

        private void miStatusBar_Click(object? sender, EventArgs e)
        {
            miStatusBar.Checked = !miStatusBar.Checked;
            statusStrip1.Visible = miStatusBar.Checked;
        }

        private void OpenUrl(string url)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }

        private void miCloseTab_Click(object? sender, EventArgs e)
        {
            TabPage? tab = tabControl1.SelectedTab;
            if (tab != null) tabControl1.TabPages.Remove(tab);
        }

        private void miAbout_Click(object? sender, EventArgs e)
        {
            using Form f = new Form
            {
                Text = "About",
                BackColor = Color.Teal,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ClientSize = new Size(440, 320)
            };

            string[] lines =
            {
                "Тэмдэглэлийн дэвтэр",
                "Version 1.0",
                "Copyright : © 2019 МЗБ-3 (МУБИС)",
                "All rights reserved",
                "Оюутан: Б.Хишигжаргал",
                "Оюутны код: M.IT24D009"
            };

            int top = 20;
            foreach (string line in lines)
            {
                Label lbl = new Label
                {
                    Text = line,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 14),
                    AutoSize = true,
                    Left = 20,
                    Top = top
                };
                f.Controls.Add(lbl);
                top += 45;
            }

            Button ok = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Left = 345,
                Top = 275,
                Width = 80
            };
            f.Controls.Add(ok);
            f.AcceptButton = ok;
            f.ShowDialog(this);
        }

        private void miDateTime_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb != null) rtb.SelectedText = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        }

        private void miClear_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb == null) return;
            if (MessageBox.Show("Текстийг цэвэрлэх үү?", "Анхаар", MessageBoxButtons.YesNo) == DialogResult.Yes)
                rtb.Clear();
        }

        private void miWordCount_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb == null) return;
            string text = rtb.Text;
            int words = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            MessageBox.Show("Үг: " + words + "\nТэмдэгт: " + text.Length, "Тоолуур");
        }

        private void miZoomIn_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb != null)
                rtb.Font = new Font(rtb.Font.FontFamily, rtb.Font.Size + 2);
        }

        private void miZoomOut_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb != null && rtb.Font.Size > 6)
                rtb.Font = new Font(rtb.Font.FontFamily, rtb.Font.Size - 2);
        }

        private void tbNext_Click(object? sender, EventArgs e)
        {
            if (tabControl1.TabCount == 0) return;
            tabControl1.SelectedIndex = (tabControl1.SelectedIndex + 1) % tabControl1.TabCount;
        }

        private void tbImage_Click(object? sender, EventArgs e)
        {
            RichTextBox? rtb = Current;
            if (rtb == null) return;
            using OpenFileDialog dlg = new OpenFileDialog { Filter = "Image|*.png;*.jpg;*.jpeg;*.bmp" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            using Image img = Image.FromFile(dlg.FileName);
            Clipboard.SetImage(img);
            rtb.Paste();
        }
    }
}