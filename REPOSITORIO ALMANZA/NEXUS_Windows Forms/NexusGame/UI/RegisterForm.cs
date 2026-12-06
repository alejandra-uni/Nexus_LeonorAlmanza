using NexusGame.Data;
using NexusGame.Models;

namespace NexusGame.UI;

public class RegisterForm : Form
{
    private readonly TextBox name = new();
    private readonly NumericUpDown age = new();
    private readonly ComboBox reality = new();
    private readonly NumericUpDown energy = new();
    private readonly NumericUpDown stability = new();

    public RegisterForm()
    {
        Text = "NEXUS // Registro de explorador";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(760, 610);
        BackColor = Theme.Back;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var heading = Theme.Label("REGISTRO DE CADETE", 23, Theme.Cyan, true);
        heading.Location = new Point(42, 28);
        var note = Theme.Label("Identificación requerida para autorizar la inmersión.", 10, Color.Silver);
        note.Location = new Point(46, 78);

        int y = 135;
        AddField("NOMBRE DEL EXPLORADOR", name, ref y);
        age.Minimum = 1; age.Maximum = 99; age.Value = 18;
        AddField("EDAD", age, ref y);
        reality.DropDownStyle = ComboBoxStyle.DropDownList;
        reality.Items.AddRange(new object[] { "IRIS-07", "IRIS-12", "IRIS-21" });
        reality.SelectedIndex = 0;
        AddField("REALIDAD INICIAL", reality, ref y);
        energy.Minimum = 0; energy.Maximum = 100; energy.Value = 100;
        AddField("ENERGÍA INICIAL", energy, ref y);
        stability.Minimum = 0; stability.Maximum = 100; stability.Value = 100;
        AddField("ESTABILIDAD INICIAL", stability, ref y);

        var start = Theme.Button("VERIFICAR Y CONECTAR", Theme.Purple);
        start.Location = new Point(45, 520); start.Size = new Size(260, 48);
        start.Click += StartGame;
        Controls.AddRange(new Control[] { heading, note, start });
    }

    private void AddField(string caption, Control input, ref int y)
    {
        var l = Theme.Label(caption, 9, Theme.Cyan, true);
        l.Location = new Point(48, y);
        input.Location = new Point(48, y + 24);
        input.Size = new Size(650, 32);
        input.Font = new Font("Segoe UI", 11);
        input.BackColor = Theme.Panel2;
        input.ForeColor = Theme.Text;
        if (input is TextBox tb) tb.BorderStyle = BorderStyle.FixedSingle;
        if (input is ComboBox cb) cb.FlatStyle = FlatStyle.Flat;
        if (input is NumericUpDown n) { n.BorderStyle = BorderStyle.FixedSingle; n.TextAlign = HorizontalAlignment.Left; }
        Controls.Add(l); Controls.Add(input);
        y += 76;
    }

    private void StartGame(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(name.Text))
        {
            MessageBox.Show("Escribe el nombre del cadete.", "NEXUS");
            return;
        }

        var cadete = new Cadete(name.Text.Trim(), (int)age.Value, reality.Text, (int)energy.Value, (int)stability.Value);
        if (cadete.Edad < 18 || cadete.Energia < 40 || cadete.Estabilidad < 50)
        {
            MessageBox.Show("INMERSIÓN RECHAZADA.\nSe requiere edad mínima de 18, energía de 40 y estabilidad de 50.",
                "NEXUS // Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var repo = new NexusRepository();
            cadete.CadeteId = repo.CrearCadete(cadete);
            int partidaId = repo.CrearPartida(cadete.CadeteId, cadete.Realidad);
            Hide();
            using var hub = new HubForm(cadete, partidaId);
            hub.ShowDialog();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo guardar el cadete en SQL Server.\n" + ex.Message,
                "NEXUS // SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
