namespace NexusGame.UI;

public class IntroForm : Form
{
    public IntroForm()
    {
        Text = "NEXUS // Training System";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(980, 600);
        MinimumSize = new Size(850, 540);
        BackColor = Theme.Back;
        ForeColor = Theme.Text;

        var title = new Label {
            Text = "N E X U S", ForeColor = Theme.Cyan,
            Font = new Font("Segoe UI", 42, FontStyle.Bold),
            AutoSize = true, Location = new Point(65, 90)
        };
        var sub = new Label {
            Text = "TRAINING  //  MULTIVERSE EXPLORATION",
            ForeColor = Theme.Purple, Font = new Font("Consolas", 13, FontStyle.Bold),
            AutoSize = true, Location = new Point(76, 165)
        };
        var desc = new Label {
            Text = "La red IRIS ha detectado tres realidades inestables.\nTu misión: explorar, recuperar recursos y mantener\nla conexión antes de que la señal se pierda.",
            ForeColor = Theme.Text, Font = new Font("Segoe UI", 14),
            AutoSize = true, Location = new Point(78, 245)
        };
        var line = new Panel { BackColor = Theme.Cyan, Location = new Point(78, 215), Size = new Size(500, 2) };
        var start = Theme.Button("INICIAR SECUENCIA  →", Theme.Purple);
        start.Location = new Point(78, 390);
        start.Size = new Size(260, 52);
        start.Click += (_, _) => { Hide(); using var f = new RegisterForm(); f.ShowDialog(); Close(); };

        var footer = Theme.Label("NEXUS SYSTEM  •  IRIS NETWORK  •  BUILD 01", 9, Color.Gray);
        footer.Location = new Point(80, 510);
        Controls.AddRange(new Control[] { title, sub, desc, line, start, footer });

        var orb = new Panel { BackColor = Theme.Panel2, Size = new Size(230, 230), Location = new Point(650, 170) };
        orb.Paint += (_, e) => {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(Theme.Cyan, 3);
            e.Graphics.DrawEllipse(pen, 20, 20, 190, 190);
            using var pen2 = new Pen(Theme.Purple, 2);
            e.Graphics.DrawEllipse(pen2, 50, 50, 130, 130);
            using var brush = new SolidBrush(Theme.Cyan);
            e.Graphics.FillEllipse(brush, 105, 105, 20, 20);
        };
        Controls.Add(orb);
    }
}
