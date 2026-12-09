using System.Drawing.Printing;
using System.Text;

namespace TemdegleliinDevter;

public class MainForm : Form
{
    private readonly MenuStrip menu = new();
    private readonly ToolStrip tool = new();
    private readonly TabControl tabs = new();
    private readonly StatusStrip status = new();
    private readonly ToolStripStatusLabel readyLabel = new() { Text = "Ready" };
    private readonly ToolStripStatusLabel rowLabel = new() { Text = "Мөр" };
    private readonly ToolStripStatusLabel colLabel = new() { Text = "Багана" };
    private readonly ToolStripStatusLabel lineLabel = new() { Text = "Line: 1" };
    private readonly ToolStripStatusLabel spring = new() { Spring = true };
    private int untitledCount = 1;
    private float zoom = 10f;
    private bool showStatus = true;
    private bool wordWrap = true;
    private bool darkMode;

    public MainForm()
    {
        Text = "Тэмдэглэлийн дэвтэр | Тэмдэглэл";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1100, 720);
        MinimumSize = new Size(800, 500);
        Font = new Font("Microsoft Sans Serif", 9.5f);
        KeyPreview = true;

        BuildMenu();
        BuildToolbar();
        BuildTabs();
        BuildStatus();

        Controls.Add(tabs);
        Controls.Add(tool);
        Controls.Add(menu);
        Controls.Add(status);
        MainMenuStrip = menu;

        AddNewTab("Тэмдэглэл");
        AddNewTab("Шинэ тэмдэглэл");
        tabs.SelectedIndex = 0;

        tabs.SelectedIndexChanged += (_, _) => UpdateStatus();
        tabs.MouseUp += Tabs_MouseUp;
        KeyDown += MainForm_KeyDown;
        FormClosing += MainForm_FormClosing;
        UpdateStatus();
    }

    private void BuildMenu()
    {
        menu.Dock = DockStyle.Top;
        menu.Items.AddRange(new ToolStripItem[]
        {
            MakeMenu("Файл",
                Item("Шинэ", NewTab, Keys.Control | Keys.N),
                Item("Нээх...", OpenFile, Keys.Control | Keys.O),
                Item("Хадгалах", SaveFile, Keys.Control | Keys.S),
                Item("Өөрөөр хадгалах...", SaveFileAs, Keys.Control | Keys.Shift | Keys.S),
                new ToolStripSeparator(),
                Item("Хэвлэх...", PrintCurrent),
                new ToolStripSeparator(),
                Item("Гарах", Close, Keys.Alt | Keys.F4)),

            MakeMenu("Засвар",
                Item("Буцаах", Undo, Keys.Control | Keys.Z),
                Item("Дахин хийх", Redo, Keys.Control | Keys.Y),
                new ToolStripSeparator(),
                Item("Таслах", Cut, Keys.Control | Keys.X),
                Item("Хуулах", Copy, Keys.Control | Keys.C),
                Item("Буулгах", Paste, Keys.Control | Keys.V),
                Item("Бүгдийг сонгох", SelectAll, Keys.Control | Keys.A),
                new ToolStripSeparator(),
                Item("Хайх...", FindText, Keys.Control | Keys.F),
                Item("Солих...", ReplaceText, Keys.Control | Keys.H)),

            MakeMenu("Үзэх",
                Item("Томруулах", ZoomIn, Keys.Control | Keys.Add),
                Item("Жижигрүүлэх", ZoomOut, Keys.Control | Keys.Subtract),
                Item("Хэвийн хэмжээ", ZoomReset, Keys.Control | Keys.D0),
                new ToolStripSeparator(),
                CheckItem("Үг шилжүүлэх", wordWrap, ToggleWordWrap),
                CheckItem("Төлөвийн мөр", showStatus, ToggleStatus)),

            MakeMenu("Вэб Апп"),

            MakeMenu("Цонх",
                Item("Дараагийн таб", NextTab, Keys.Control | Keys.Tab),
                Item("Өмнөх таб", PreviousTab, Keys.Control | Keys.Shift | Keys.Tab),
                Item("Одоогийн табыг хаах", CloseCurrentTab, Keys.Control | Keys.W)),

            MakeMenu("Тусламж",
                Item("Тэмдэглэлийн дэвтрийн тухай", ShowAbout)),

            MakeMenu("Бусад",
                Item("Цайвар / бараан горим", ToggleTheme))
        });
    }

    private ToolStripMenuItem MakeMenu(string text, params ToolStripItem[] items)
    {
        var m = new ToolStripMenuItem(text);
        m.DropDownItems.AddRange(items);
        return m;
    }

    private ToolStripMenuItem Item(string text, Action action, Keys shortcut = Keys.None)
    {
        var item = new ToolStripMenuItem(text);
        if (shortcut != Keys.None) item.ShortcutKeys = shortcut;
        item.Click += (_, _) => action();
        return item;
    }

    private ToolStripMenuItem CheckItem(string text, bool check, Action action)
    {
        var item = new ToolStripMenuItem(text) { Checked = check, CheckOnClick = true };
        item.Click += (_, _) => action();
        return item;
    }

    private void BuildToolbar()
    {
        // Стандарт WinForms ToolStrip: зөвхөн дүрсүүдийг тохируулна.
        tool.Dock = DockStyle.Top;
        tool.GripStyle = ToolStripGripStyle.Hidden;
        tool.RenderMode = ToolStripRenderMode.System;
        tool.ImageScalingSize = new Size(20, 20);
        tool.ShowItemToolTips = true;

        tool.Items.Add(IconButton("Зураг оруулах", "image", NewTab));
        tool.Items.Add(IconButton("Шинэ", "new", NewTab));
        tool.Items.Add(IconButton("Нээх", "open", OpenFile));
        tool.Items.Add(IconButton("Хадгалах", "save", SaveFile));
        tool.Items.Add(IconButton("Хэвлэх", "print", PrintCurrent));
        tool.Items.Add(new ToolStripSeparator());
        tool.Items.Add(IconButton("Таслах", "cut", Cut));
        tool.Items.Add(IconButton("Хуулах", "copy", Copy));
        tool.Items.Add(IconButton("Буулгах", "paste", Paste));
        tool.Items.Add(new ToolStripSeparator());
        tool.Items.Add(IconButton("Тусламж", "help", ShowAbout));
    }

    private ToolStripButton IconButton(string tip, string iconName, Action action)
    {
        var button = new ToolStripButton
        {
            ToolTipText = tip,
            Image = DrawToolbarIcon(iconName),
            DisplayStyle = ToolStripItemDisplayStyle.Image,
            ImageTransparentColor = Color.Magenta,
            AutoSize = true
        };
        button.Click += (_, _) => action();
        return button;
    }

    // ToolStrip-ийн стандарт харагдах байдлыг хэвээр үлдээн, дүрсийг тусад нь зурна.
    private Bitmap DrawToolbarIcon(string name)
    {
        var bmp = new Bitmap(20, 20);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Color.Magenta);

        using var dark = new Pen(Color.FromArgb(65, 70, 75), 1.25f);
        using var blue = new SolidBrush(Color.FromArgb(45, 145, 210));
        using var lightBlue = new SolidBrush(Color.FromArgb(190, 225, 248));
        using var yellow = new SolidBrush(Color.FromArgb(245, 180, 65));
        using var white = new SolidBrush(Color.White);
        using var gray = new SolidBrush(Color.FromArgb(225, 229, 233));
        using var green = new SolidBrush(Color.FromArgb(70, 160, 105));

        switch (name)
        {
            case "image":
                g.FillRectangle(white, 2, 3, 16, 14);
                g.DrawRectangle(dark, 2, 3, 16, 14);
                g.FillEllipse(yellow, 5, 5, 4, 4);
                g.FillPolygon(green, new[] { new Point(3, 16), new Point(8, 10), new Point(11, 13), new Point(14, 9), new Point(18, 16) });
                break;

            case "new":
                g.FillRectangle(white, 4, 1, 12, 18);
                g.DrawRectangle(dark, 4, 1, 12, 18);
                g.DrawLine(dark, 7, 6, 13, 6);
                g.DrawLine(dark, 7, 9, 13, 9);
                g.DrawLine(dark, 7, 12, 11, 12);
                break;

            case "open":
                g.FillPolygon(yellow, new[] { new Point(1, 5), new Point(7, 5), new Point(9, 7), new Point(18, 7), new Point(16, 17), new Point(2, 17) });
                g.DrawPolygon(dark, new[] { new Point(1, 5), new Point(7, 5), new Point(9, 7), new Point(18, 7), new Point(16, 17), new Point(2, 17) });
                g.DrawLine(dark, 2, 9, 18, 9);
                break;

            case "save":
                g.FillRectangle(blue, 2, 1, 16, 18);
                g.DrawRectangle(dark, 2, 1, 16, 18);
                g.FillRectangle(white, 5, 2, 9, 6);
                g.FillRectangle(white, 5, 12, 10, 6);
                g.DrawRectangle(dark, 5, 12, 10, 6);
                g.FillRectangle(gray, 7, 13, 6, 3);
                break;

            case "print":
                g.FillRectangle(gray, 5, 1, 10, 6);
                g.DrawRectangle(dark, 5, 1, 10, 6);
                g.FillRectangle(white, 3, 7, 14, 7);
                g.DrawRectangle(dark, 3, 7, 14, 7);
                g.FillRectangle(white, 5, 12, 10, 7);
                g.DrawRectangle(dark, 5, 12, 10, 7);
                g.FillEllipse(blue, 14, 9, 2, 2);
                break;

            case "cut":
                g.DrawLine(dark, 6, 7, 17, 17);
                g.DrawLine(dark, 6, 14, 17, 4);
                g.DrawEllipse(dark, 1, 2, 7, 7);
                g.DrawEllipse(dark, 1, 12, 7, 7);
                break;

            case "copy":
                g.FillRectangle(gray, 7, 2, 11, 14);
                g.DrawRectangle(dark, 7, 2, 11, 14);
                g.FillRectangle(white, 3, 5, 11, 14);
                g.DrawRectangle(dark, 3, 5, 11, 14);
                g.DrawLine(dark, 6, 9, 11, 9);
                g.DrawLine(dark, 6, 12, 11, 12);
                break;

            case "paste":
                g.FillRectangle(white, 3, 4, 14, 15);
                g.DrawRectangle(dark, 3, 4, 14, 15);
                g.FillRectangle(gray, 7, 1, 6, 5);
                g.DrawRectangle(dark, 7, 1, 6, 5);
                g.DrawLine(dark, 6, 9, 14, 9);
                g.DrawLine(dark, 6, 12, 14, 12);
                g.DrawLine(dark, 6, 15, 12, 15);
                break;

            case "help":
                g.FillEllipse(blue, 1, 1, 18, 18);
                using (var f = new Font("Arial", 14, FontStyle.Bold))
                using (var b = new SolidBrush(Color.White))
                    g.DrawString("?", f, b, 4, 1);
                break;
        }

        return bmp;
    }

    private void BuildTabs()
    {
        tabs.Dock = DockStyle.Fill;
        tabs.Multiline = false;
        tabs.HotTrack = true;
        tabs.Padding = new Point(10, 4);
    }

    private void BuildStatus()
    {
        status.Dock = DockStyle.Bottom;
        status.Items.AddRange(new ToolStripItem[] { readyLabel, new ToolStripSeparator(), rowLabel, colLabel, spring, lineLabel });
    }

    private void AddNewTab(string title = "Шинэ тэмдэглэл")
    {
        var editor = new EditorControl
        {
            Dock = DockStyle.Fill,
            FontSize = zoom,
            WordWrap = wordWrap,
            DarkMode = darkMode
        };
        editor.Editor.SelectionChanged += (_, _) => UpdateStatus();
        editor.Editor.TextChanged += (_, _) =>
        {
            var page = tabs.TabPages.Cast<TabPage>().FirstOrDefault(p => p.Controls.Contains(editor));
            if (page != null && !page.Text.EndsWith("*")) page.Text += "*";
            UpdateStatus();
        };

        var page = new TabPage(title) { Padding = Padding.Empty };
        page.Controls.Add(editor);
        tabs.TabPages.Add(page);
        tabs.SelectedTab = page;
        editor.Editor.Focus();
        UpdateStatus();
    }

    private EditorControl? CurrentEditor =>
        tabs.SelectedTab?.Controls.OfType<EditorControl>().FirstOrDefault();

    private string CurrentTitle => tabs.SelectedTab?.Text.TrimEnd('*') ?? "Тэмдэглэл";

    private void NewTab() => AddNewTab($"Шинэ тэмдэглэл {untitledCount++}");

    private void OpenFile()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Текст файл (*.txt)|*.txt|Бүх файл (*.*)|*.*",
            Title = "Тэмдэглэл нээх"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var text = File.ReadAllText(dialog.FileName, Encoding.UTF8);
            AddNewTab(Path.GetFileName(dialog.FileName));
            var editor = CurrentEditor!;
            editor.Editor.Text = text;
            editor.FilePath = dialog.FileName;
            tabs.SelectedTab!.Text = Path.GetFileName(dialog.FileName);
            readyLabel.Text = "Нээгдлээ";
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Файл нээхэд алдаа гарлаа", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void SaveFile()
    {
        var editor = CurrentEditor;
        if (editor == null) return;
        if (string.IsNullOrWhiteSpace(editor.FilePath)) { SaveFileAs(); return; }
        SaveToPath(editor, editor.FilePath);
    }

    private void SaveFileAs()
    {
        var editor = CurrentEditor;
        if (editor == null) return;
        using var dialog = new SaveFileDialog
        {
            Filter = "Текст файл (*.txt)|*.txt|Бүх файл (*.*)|*.*",
            DefaultExt = "txt",
            FileName = CurrentTitle.Replace("*", ""),
            Title = "Тэмдэглэл хадгалах"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        SaveToPath(editor, dialog.FileName);
    }

    private void SaveToPath(EditorControl editor, string path)
    {
        try
        {
            File.WriteAllText(path, editor.Editor.Text, new UTF8Encoding(true));
            editor.FilePath = path;
            if (tabs.SelectedTab != null) tabs.SelectedTab.Text = Path.GetFileName(path);
            readyLabel.Text = "Хадгалагдлаа";
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message, "Хадгалахад алдаа гарлаа", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void PrintCurrent()
    {
        var text = CurrentEditor?.Editor.Text;
        if (text == null) return;
        using var doc = new PrintDocument();
        doc.DocumentName = CurrentTitle;
        doc.PrintPage += (_, e) =>
        {
            e.Graphics.DrawString(text, Font, Brushes.Black, e.MarginBounds);
            e.HasMorePages = false;
        };
        using var dialog = new PrintDialog { Document = doc, UseEXDialog = true };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try { doc.Print(); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message); }
        }
    }

    private void Undo() { if (CurrentEditor?.Editor.CanUndo == true) CurrentEditor.Editor.Undo(); }
    private void Redo() { if (CurrentEditor?.Editor.CanRedo == true) CurrentEditor.Editor.Redo(); }
    private void Cut() => CurrentEditor?.Editor.Cut();
    private void Copy() => CurrentEditor?.Editor.Copy();
    private void Paste() => CurrentEditor?.Editor.Paste();
    private void SelectAll() => CurrentEditor?.Editor.SelectAll();

    private void FindText()
    {
        var editor = CurrentEditor?.Editor;
        if (editor == null) return;
        string? term = Prompt.Show(this, "Хайх үгээ оруулна уу:", "Хайх");
        if (string.IsNullOrEmpty(term)) return;
        int start = Math.Max(editor.SelectionStart + editor.SelectionLength, 0);
        int index = editor.Text.IndexOf(term, start, StringComparison.CurrentCultureIgnoreCase);
        if (index < 0) index = editor.Text.IndexOf(term, StringComparison.CurrentCultureIgnoreCase);
        if (index < 0) MessageBox.Show(this, "Хайсан текст олдсонгүй.");
        else { editor.Select(index, term.Length); editor.Focus(); }
    }

    private void ReplaceText()
    {
        var editor = CurrentEditor?.Editor;
        if (editor == null) return;
        string? find = Prompt.Show(this, "Хайх үг:", "Солих");
        if (string.IsNullOrEmpty(find)) return;
        string? replace = Prompt.Show(this, "Орлуулах үг:", "Солих");
        if (replace == null) return;
        editor.Text = editor.Text.Replace(find, replace, StringComparison.CurrentCultureIgnoreCase);
    }

    private void ZoomIn() => ChangeZoom(1);
    private void ZoomOut() => ChangeZoom(-1);
    private void ZoomReset() { zoom = 10f; ApplyZoom(); }
    private void ChangeZoom(float delta) { zoom = Math.Clamp(zoom + delta, 7f, 36f); ApplyZoom(); }
    private void ApplyZoom() { if (CurrentEditor != null) CurrentEditor.FontSize = zoom; foreach (TabPage p in tabs.TabPages) if (p.Controls.OfType<EditorControl>().FirstOrDefault() is { } e) e.FontSize = zoom; }

    private void ToggleWordWrap()
    {
        wordWrap = !wordWrap;
        foreach (TabPage p in tabs.TabPages) if (p.Controls.OfType<EditorControl>().FirstOrDefault() is { } e) e.WordWrap = wordWrap;
    }

    private void ToggleStatus() { showStatus = !showStatus; status.Visible = showStatus; }

    private void NextTab() { if (tabs.TabCount > 1) tabs.SelectedIndex = (tabs.SelectedIndex + 1) % tabs.TabCount; }
    private void PreviousTab() { if (tabs.TabCount > 1) tabs.SelectedIndex = (tabs.SelectedIndex - 1 + tabs.TabCount) % tabs.TabCount; }

    private void CloseCurrentTab()
    {
        if (tabs.SelectedTab == null) return;
        var page = tabs.SelectedTab;
        if (page.Text.EndsWith("*"))
        {
            var answer = MessageBox.Show(this, "Өөрчлөлтийг хадгалах уу?", "Тэмдэглэл хаах", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) return;
            if (answer == DialogResult.Yes) SaveFile();
        }
        tabs.TabPages.Remove(page);
        page.Dispose();
        if (tabs.TabCount == 0) AddNewTab();
    }

    private void Tabs_MouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Middle) return;
        for (int i = 0; i < tabs.TabCount; i++)
            if (tabs.GetTabRect(i).Contains(e.Location)) { tabs.SelectedIndex = i; CloseCurrentTab(); return; }
    }

    private void ShowAbout()
    {
        using var about = new AboutForm();
        about.ShowDialog(this);
    }

    private void ToggleTheme()
    {
        darkMode = !darkMode;
        foreach (TabPage p in tabs.TabPages)
            if (p.Controls.OfType<EditorControl>().FirstOrDefault() is { } e) e.DarkMode = darkMode;
    }

    private void UpdateStatus()
    {
        var editor = CurrentEditor?.Editor;
        if (editor == null) { lineLabel.Text = "Line: 1"; return; }
        int index = editor.SelectionStart;
        int line = editor.GetLineFromCharIndex(index) + 1;
        int first = editor.GetFirstCharIndexOfCurrentLine();
        int column = index - Math.Max(first, 0) + 1;
        rowLabel.Text = $"Мөр: {line}";
        colLabel.Text = $"Багана: {column}";
        lineLabel.Text = $"Line: {line}";
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Tab) { if (e.Shift) PreviousTab(); else NextTab(); e.SuppressKeyPress = true; }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        foreach (TabPage page in tabs.TabPages)
        {
            if (!page.Text.EndsWith("*")) continue;
            tabs.SelectedTab = page;
            var answer = MessageBox.Show(this, $"“{page.Text.TrimEnd('*')}” тэмдэглэл хадгалагдаагүй байна. Хадгалах уу?",
                "Гарах", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) { e.Cancel = true; return; }
            if (answer == DialogResult.Yes) SaveFile();
        }
    }
}

public sealed class EditorControl : UserControl
{
    private readonly Panel linePanel = new() { Dock = DockStyle.Left, Width = 42, BackColor = Color.FromArgb(245, 245, 245) };
    private readonly RichTextBox textBox = new()
    {
        Dock = DockStyle.Fill,
        BorderStyle = BorderStyle.None,
        AcceptsTab = true,
        DetectUrls = true,
        WordWrap = true,
        HideSelection = false,
        Font = new Font("Microsoft Sans Serif", 10f),
        ScrollBars = RichTextBoxScrollBars.Vertical
    };

    public RichTextBox Editor => textBox;
    public string? FilePath { get; set; }
    public float FontSize
    {
        get => textBox.Font.Size;
        set { textBox.Font = new Font(textBox.Font.FontFamily, value); linePanel.Invalidate(); }
    }
    public bool WordWrap
    {
        get => textBox.WordWrap;
        set { textBox.WordWrap = value; textBox.ScrollBars = value ? RichTextBoxScrollBars.Vertical : RichTextBoxScrollBars.Both; linePanel.Invalidate(); }
    }
    private bool dark;
    public bool DarkMode
    {
        get => dark;
        set
        {
            dark = value;
            textBox.BackColor = dark ? Color.FromArgb(30, 30, 30) : Color.White;
            textBox.ForeColor = dark ? Color.Gainsboro : Color.Black;
            linePanel.BackColor = dark ? Color.FromArgb(45, 45, 45) : Color.FromArgb(245, 245, 245);
            linePanel.ForeColor = dark ? Color.Silver : Color.DimGray;
            linePanel.Invalidate();
        }
    }

    public EditorControl()
    {
        Controls.Add(textBox);
        Controls.Add(linePanel);
        linePanel.Paint += DrawLineNumbers;
        textBox.TextChanged += (_, _) => linePanel.Invalidate();
        textBox.SelectionChanged += (_, _) => linePanel.Invalidate();
        textBox.VScroll += (_, _) => linePanel.Invalidate();
        textBox.Resize += (_, _) => linePanel.Invalidate();
        textBox.MouseWheel += (_, _) => linePanel.Invalidate();
        textBox.KeyUp += (_, _) => linePanel.Invalidate();
    }

    private void DrawLineNumbers(object? sender, PaintEventArgs e)
    {
        e.Graphics.Clear(linePanel.BackColor);
        int totalLines = Math.Max(textBox.Lines.Length, 1);
        using var brush = new SolidBrush(dark ? Color.Silver : Color.DimGray);
        using var font = new Font("Consolas", FontSize - 1);
        for (int i = 0; i < totalLines; i++)
        {
            int charIndex = textBox.GetFirstCharIndexFromLine(i);
            if (charIndex < 0) continue;
            Point pos = textBox.GetPositionFromCharIndex(charIndex);
            if (pos.Y < -font.Height || pos.Y > linePanel.Height) continue;
            string number = (i + 1).ToString();
            SizeF size = e.Graphics.MeasureString(number, font);
            e.Graphics.DrawString(number, font, brush, linePanel.Width - size.Width - 7, pos.Y);
        }
        using var pen = new Pen(dark ? Color.DimGray : Color.LightGray);
        e.Graphics.DrawLine(pen, linePanel.Width - 1, 0, linePanel.Width - 1, linePanel.Height);
    }
}

public static class Prompt
{
    public static string? Show(IWin32Window owner, string message, string title)
    {
        using var form = new Form { Text = title, FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, Width = 390, Height = 145, MinimizeBox = false, MaximizeBox = false };
        var label = new Label { Text = message, Left = 12, Top = 12, Width = 350 };
        var input = new TextBox { Left = 12, Top = 38, Width = 350 };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 202, Top = 72, Width = 75 };
        var cancel = new Button { Text = "Болих", DialogResult = DialogResult.Cancel, Left = 287, Top = 72, Width = 75 };
        form.Controls.AddRange(new Control[] { label, input, ok, cancel });
        form.AcceptButton = ok; form.CancelButton = cancel;
        return form.ShowDialog(owner) == DialogResult.OK ? input.Text : null;
    }
}
