using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Lab07
{
    public partial class Form1 : Form
    {
        // Елементи меню
        MenuStrip menuStrip;
        ToolStripMenuItem menuFile, menuNew, menuOpen, menuSave, menuExit;
        ToolStripMenuItem menuEdit, menuFont, menuAlign, menuAlignLeft, menuAlignCenter, menuAlignRight;
        ToolStripMenuItem menuInsertImage, menuHighlight;
        ToolStripMenuItem menuLang, menuLangUkr, menuLangEng;

        public Form1()
        {
            // Налаштування головного MDI вікна
            this.IsMdiContainer = true;
            this.Text = "Багатовіконний редактор";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Ініціалізація меню
            menuStrip = new MenuStrip();

            // Меню файл
            menuFile = new ToolStripMenuItem("Файл");
            menuNew = new ToolStripMenuItem("Створити", null, (s, e) => CreateNewDocument());
            menuOpen = new ToolStripMenuItem("Відкрити", null, (s, e) => OpenDocument());
            menuSave = new ToolStripMenuItem("Зберегти (RTF)", null, (s, e) => SaveDocument());
            menuExit = new ToolStripMenuItem("Вихід", null, (s, e) => this.Close());
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuNew, menuOpen, menuSave, new ToolStripSeparator(), menuExit });

            // Меню правка
            menuEdit = new ToolStripMenuItem("Правка");
            menuFont = new ToolStripMenuItem("Шрифт...", null, (s, e) => ChangeFont());

            menuAlign = new ToolStripMenuItem("Вирівнювання");
            menuAlignLeft = new ToolStripMenuItem("По лівому краю", null, (s, e) => AlignText(HorizontalAlignment.Left));
            menuAlignCenter = new ToolStripMenuItem("По центру", null, (s, e) => AlignText(HorizontalAlignment.Center));
            menuAlignRight = new ToolStripMenuItem("По правому краю", null, (s, e) => AlignText(HorizontalAlignment.Right));
            menuAlign.DropDownItems.AddRange(new ToolStripItem[] { menuAlignLeft, menuAlignCenter, menuAlignRight });

            menuInsertImage = new ToolStripMenuItem("Вставити зображення", null, (s, e) => InsertImage());
            menuHighlight = new ToolStripMenuItem("Підсвітка синтаксису C/C++", null, (s, e) => HighlightSyntax());
            menuEdit.DropDownItems.AddRange(new ToolStripItem[] { menuFont, menuAlign, menuInsertImage, menuHighlight });

            // Мова 
            menuLang = new ToolStripMenuItem("Мова / Language");
            menuLangUkr = new ToolStripMenuItem("Українська", null, (s, e) => SetLanguage("uk"));
            menuLangEng = new ToolStripMenuItem("English", null, (s, e) => SetLanguage("en"));
            menuLang.DropDownItems.AddRange(new ToolStripItem[] { menuLangUkr, menuLangEng });

            // Збирання меню
            menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuEdit, menuLang });
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        // Допоміжний метод для отримання активного дочірнього вікна
        private ChildForm GetActiveChild() => this.ActiveMdiChild as ChildForm;


        // Методи для роботи з документом
        private void CreateNewDocument()
        {
            ChildForm child = new ChildForm();
            child.MdiParent = this;
            child.Text = "Новий документ " + this.MdiChildren.Length;
            child.Show();
        }

        private void OpenDocument()
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "RTF Files|*.rtf|Text Files|*.txt" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ChildForm child = new ChildForm();
                    child.MdiParent = this;
                    child.Text = Path.GetFileName(ofd.FileName);
                    if (ofd.FileName.EndsWith(".rtf"))
                        child.rtb.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                    else
                        child.rtb.Text = File.ReadAllText(ofd.FileName);
                    child.Show();
                }
            }
        }

        private void SaveDocument()
        {
            var child = GetActiveChild();
            if (child == null) return;

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "RTF Document|*.rtf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    child.rtb.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                    child.Text = Path.GetFileName(sfd.FileName);
                    MessageBox.Show("Документ збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Методи правки та форматування
        private void ChangeFont()
        {
            var child = GetActiveChild();
            if (child == null) return;

            using (FontDialog fd = new FontDialog())
            {
                fd.Font = child.rtb.SelectionFont;
                if (fd.ShowDialog() == DialogResult.OK)
                    child.rtb.SelectionFont = fd.Font;
            }
        }

        private void AlignText(HorizontalAlignment alignment)
        {
            var child = GetActiveChild();
            if (child != null)
                child.rtb.SelectionAlignment = alignment;
        }

        private void InsertImage()
        {
            var child = GetActiveChild();
            if (child == null) return;

            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    Image img = Image.FromFile(ofd.FileName);
                    Clipboard.SetImage(img);
                    child.rtb.Paste();
                }
            }
        }

        private void HighlightSyntax()
        {
            var child = GetActiveChild();
            if (child == null) return;

            var rtb = child.rtb;
            // Ключові слова C/C++/C#
            string keywords = @"\b(int|void|string|char|bool|if|else|for|while|return|class|public|private|namespace|using)\b";
            MatchCollection matches = Regex.Matches(rtb.Text, keywords);

            // Зберігаємо поточну позицію курсора
            int originalIndex = rtb.SelectionStart;
            int originalLength = rtb.SelectionLength;

            // Скидаємо колір тексту на чорний
            rtb.SelectionStart = 0;
            rtb.SelectionLength = rtb.Text.Length;
            rtb.SelectionColor = Color.Black;

            // Фарбуємо знайдені слова у синій
            foreach (Match m in matches)
            {
                rtb.SelectionStart = m.Index;
                rtb.SelectionLength = m.Length;
                rtb.SelectionColor = Color.Blue;
            }

            // Повертаємо курсор
            rtb.SelectionStart = originalIndex;
            rtb.SelectionLength = originalLength;
            rtb.SelectionColor = Color.Black;
        }

        // Метод локалізації
        private void SetLanguage(string lang)
        {
            if (lang == "uk")
            {
                menuFile.Text = "Файл";
                menuNew.Text = "Створити";
                menuOpen.Text = "Відкрити";
                menuSave.Text = "Зберегти (RTF)";
                menuExit.Text = "Вихід";
                menuEdit.Text = "Правка";
                menuFont.Text = "Шрифт...";
                menuAlign.Text = "Вирівнювання";
                menuAlignLeft.Text = "По лівому краю";
                menuAlignCenter.Text = "По центру";
                menuAlignRight.Text = "По правому краю";
                menuInsertImage.Text = "Вставити зображення";
                menuHighlight.Text = "Підсвітка синтаксису C/C++";
                menuLang.Text = "Мова";
            }
            else if (lang == "en")
            {
                menuFile.Text = "File";
                menuNew.Text = "New";
                menuOpen.Text = "Open";
                menuSave.Text = "Save (RTF)";
                menuExit.Text = "Exit";
                menuEdit.Text = "Edit";
                menuFont.Text = "Font...";
                menuAlign.Text = "Alignment";
                menuAlignLeft.Text = "Align Left";
                menuAlignCenter.Text = "Align Center";
                menuAlignRight.Text = "Align Right";
                menuInsertImage.Text = "Insert Image";
                menuHighlight.Text = "C/C++ Syntax Highlight";
                menuLang.Text = "Language";
            }
        }
    }

    // Клас дочірнього вікна (MDI Child)
    public class ChildForm : Form
    {
        public RichTextBox rtb;

        public ChildForm()
        {
            rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;
            // Встановлюємо шрифт за замовчуванням 
            rtb.Font = new Font("Consolas", 12);
            this.Controls.Add(rtb);
        }
    }
}