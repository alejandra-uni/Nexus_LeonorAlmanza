using System.Drawing;

namespace NexusGame.UI;

public static class Theme
{
    public static readonly Color Back = Color.FromArgb(9, 12, 25);
    public static readonly Color Panel = Color.FromArgb(18, 24, 43);
    public static readonly Color Panel2 = Color.FromArgb(25, 33, 57);
    public static readonly Color Cyan = Color.FromArgb(63, 224, 239);
    public static readonly Color Purple = Color.FromArgb(164, 91, 255);
    public static readonly Color Red = Color.FromArgb(255, 82, 112);
    public static readonly Color Green = Color.FromArgb(75, 224, 157);
    public static readonly Color Yellow = Color.FromArgb(255, 207, 92);
    public static readonly Color Text = Color.FromArgb(231, 238, 250);

    public static Button Button(string text, Color? color = null)
    {
        var b = new Button {
            Text = text, BackColor = color ?? Panel2, ForeColor = Text,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 10),
            Height = 42, Cursor = Cursors.Hand, Margin = new Padding(6),
            AutoSize = false
        };
        b.FlatAppearance.BorderColor = color ?? Cyan;
        b.FlatAppearance.BorderSize = 1;
        return b;
    }

    public static Label Label(string text, int size = 10, Color? color = null, bool bold = false)
        => new Label {
            Text = text, ForeColor = color ?? Text,
            Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
            AutoSize = true, Margin = new Padding(5)
        };

    public static Panel PanelBox()
        => new Panel { BackColor = Panel, Padding = new Padding(14), Margin = new Padding(8) };
}
