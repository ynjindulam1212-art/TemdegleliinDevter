
namespace TemdegleliinDevter;

public class AboutForm : Form
{
    public AboutForm()
    {
        Text = "About";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 310);
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        var panel = new Panel { Dock = DockStyle.Fill };

        panel.Paint += (_, e) =>
        {
            using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                panel.ClientRectangle,
                Color.FromArgb(0, 125, 170),
                Color.FromArgb(0, 175, 190), 25f);

            e.Graphics.FillRectangle(brush, panel.ClientRectangle);
        };

        var title = new Label
        {
            Text = "Тэмдэглэлийн дэвтэр",
            ForeColor = Color.White,
            Font = new Font("Microsoft Sans Serif", 22),
            AutoSize = true,
            Left = 55,
            Top = 28,
            BackColor = Color.Transparent
        };

        var version = new Label
        {
            Text = "Version   1.0",
            ForeColor = Color.White,
            Font = new Font("Microsoft Sans Serif", 14),
            AutoSize = true,
            Left = 55,
            Top = 94,
            BackColor = Color.Transparent
        };

        var copyright = new Label
        {
            Text = "Copyright : © 2026 Пх-3",
            ForeColor = Color.White,
            Font = new Font("Microsoft Sans Serif", 14),
            AutoSize = true,
            Left = 55,
            Top = 145,
            BackColor = Color.Transparent
        };

        var rights = new Label
        {
            Text = "Оюутан: Янжиндулам",
            ForeColor = Color.White,
            Font = new Font("Microsoft Sans Serif", 14),
            AutoSize = true,
            Left = 55,
            Top = 190,
            BackColor = Color.Transparent
        };

      
        var author = new Label
        {
            Text = "M.SW24D020",
            ForeColor = Color.White,
            Font = new Font("Microsoft Sans Serif", 12),
            AutoSize = true,
            Left = 55,
            Top = 230,
            BackColor = Color.Transparent
        };


        var ok = new Button
        {
            Text = "OK",
            Left = 405,
            Top = 260,
            Width = 85,
            Height = 32,
            DialogResult = DialogResult.OK
        };

        panel.Controls.AddRange(new Control[]
        {
            title, version, copyright, rights, author, ok
        });

        Controls.Add(panel);
        AcceptButton = ok;
    }
}
