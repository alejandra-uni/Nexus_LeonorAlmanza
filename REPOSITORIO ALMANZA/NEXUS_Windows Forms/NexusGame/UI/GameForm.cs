using NexusGame.Data;
using NexusGame.Models;

namespace NexusGame.UI;

public class GameForm : Form
{
    private readonly Cadete cadete;
    private readonly int partidaId;
    private readonly NexusRepository repo = new();
    private readonly System.Windows.Forms.Timer busTimer = new() { Interval = 35 };
    private readonly Label energyValue = new();
    private readonly Label stabilityValue = new();
    private readonly ProgressBar energyBar = new();
    private readonly ProgressBar stabilityBar = new();
    private readonly Label status = new();
    private readonly Label bus = new();
    private readonly Panel mapPanel = new();
    private readonly Label realityTitle = new();
    private readonly Label resourceCount = new();
    private readonly Label story = new();
    private Realidad realidad = Realidad.Catalogo()[0];
    private int playerRow, playerCol, resources;
    private bool[,] collected = new bool[6,8];
    private bool[,] fallen = new bool[6,8];
    private Button[,] tiles = new Button[6,8];
    private int busX = 20;
    private int busDirection = 1;

    public GameForm(Cadete cadete, int partidaId)
    {
        this.cadete = cadete;
        this.partidaId = partidaId;
        realidad = Realidad.Catalogo().First(x => x.Codigo == cadete.Realidad);
        FindBase();

        Text = "NEXUS // Exploration Interface";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 720);
        BackColor = Theme.Back;
        KeyPreview = true;
        KeyDown += HandleMovement;

        BuildInterface();
        UpdateStats();
        DrawMap();
        busTimer.Tick += (_, _) => {
            busX += busDirection * 8;
            if (busX > Math.Max(260, ClientSize.Width - 330)) busDirection = -1;
            if (busX < 20) busDirection = 1;
            bus.Left = busX;
        };
        busTimer.Start();
        FormClosing += (_, _) => {
            busTimer.Stop();
            try { Save(); } catch { }
        };
    }

    private void BuildInterface()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Theme.Panel };
        var logo = Theme.Label("N E X U S", 22, Theme.Cyan, true);
        logo.Location = new Point(24, 17);
        var subtitle = Theme.Label("TRAINING SYSTEM  //  IRIS NETWORK", 9, Theme.Purple, true);
        subtitle.Location = new Point(230, 31);
        header.Controls.AddRange(new Control[] { logo, subtitle });

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 100, BackColor = Theme.Panel };
        bus.Text = "╔═══ NEXUS TRANSIT ═══╗  ▣";
        bus.Font = new Font("Consolas", 13, FontStyle.Bold);
        bus.ForeColor = Theme.Yellow;
        bus.AutoSize = true;
        bus.Location = new Point(20, 12);
        var road = new Panel { BackColor = Color.FromArgb(48, 55, 75), Height = 3, Dock = DockStyle.Bottom };
        var busCaption = Theme.Label("VEHÍCULO DE EXPLORACIÓN  •  EN TRÁNSITO ENTRE REALIDADES", 8, Color.Silver);
        busCaption.Location = new Point(24, 54);
        bottom.Controls.AddRange(new Control[] { bus, busCaption, road });

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 270, BackColor = Theme.Panel, Padding = new Padding(14) };
        var profile = Theme.Label("EXPLORADOR", 10, Theme.Cyan, true);
        profile.Location = new Point(18, 18);
        var name = Theme.Label(cadete.Nombre, 16, Theme.Text, true);
        name.Location = new Point(18, 45);
        var age = Theme.Label($"CADETE  //  {cadete.Edad} AÑOS", 9, Color.Silver);
        age.Location = new Point(18, 76);

        energyValue.Location = new Point(18, 130);
        stabilityValue.Location = new Point(18, 205);
        SetupBar(energyBar, 18, 157, Theme.Green);
        SetupBar(stabilityBar, 18, 232, Theme.Purple);

        var menuTitle = Theme.Label("SISTEMA", 9, Theme.Cyan, true);
        menuTitle.Location = new Point(18, 290);
        var explore = Theme.Button("EXPLORAR REALIDAD", Theme.Purple);
        explore.Location = new Point(14, 320); explore.Size = new Size(230, 42);
        explore.Click += (_, _) => ExploreNotice();
        var analyze = Theme.Button("ANALIZAR ANOMALÍA");
        analyze.Location = new Point(14, 370); analyze.Size = new Size(230, 42);
        analyze.Click += (_, _) => Analyze();
        var recover = Theme.Button("RECUPERAR ENERGÍA");
        recover.Location = new Point(14, 420); recover.Size = new Size(230, 42);
        recover.Click += (_, _) => { cadete.RecuperarEnergia(); UpdateStats(); SaveSafe(); AddStory("IRIS: energía recuperada +20."); };
        var maps = Theme.Button("CAMBIAR REALIDAD");
        maps.Location = new Point(14, 470); maps.Size = new Size(230, 42);
        maps.Click += (_, _) => ChangeReality();
        var save = Theme.Button("GUARDAR PARTIDA");
        save.Location = new Point(14, 520); save.Size = new Size(230, 42);
        save.Click += (_, _) => SaveSafe();
        var cadets = Theme.Button("CONSULTAR CADETES");
        cadets.Location = new Point(14, 570); cadets.Size = new Size(230, 42);
        cadets.Click += (_, _) => ShowCadets();
        var exit = Theme.Button("DESCONECTAR", Theme.Red);
        exit.Location = new Point(14, 620); exit.Size = new Size(230, 42);
        exit.Click += (_, _) => Close();
        sidebar.Controls.AddRange(new Control[] { profile, name, age, energyValue, stabilityValue,
            energyBar, stabilityBar, menuTitle, explore, analyze, recover, maps, save, cadets, exit });

        var main = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Back, Padding = new Padding(18) };
        realityTitle.Text = $"{realidad.Codigo}  //  {realidad.Nombre}";
        realityTitle.Font = new Font("Segoe UI", 19, FontStyle.Bold);
        realityTitle.ForeColor = Theme.Cyan;
        realityTitle.Location = new Point(22, 16);
        realityTitle.AutoSize = true;
        var instructions = Theme.Label("Mueve el explorador con las flechas o WASD. Reúne 3 recursos (*) y evita anomalías (!).", 9, Color.Silver);
        instructions.Location = new Point(25, 58);
        mapPanel.Location = new Point(24, 100);
        mapPanel.Size = new Size(620, 410);
        mapPanel.BackColor = Theme.Panel;
        mapPanel.Padding = new Padding(14);
        resourceCount.Location = new Point(680, 112);
        resourceCount.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        resourceCount.ForeColor = Theme.Yellow;
        resourceCount.AutoSize = true;
        story.Location = new Point(680, 160);
        story.Size = new Size(350, 280);
        story.ForeColor = Theme.Text;
        story.Font = new Font("Consolas", 10);
        story.Text = ">> NEXUS ONLINE\n>> Conexión autorizada.\n>> Esperando instrucciones...";
        status.Location = new Point(25, 535);
        status.AutoSize = true;
        status.ForeColor = Theme.Green;
        main.Controls.AddRange(new Control[] { realityTitle, instructions, mapPanel, resourceCount, story, status });

        Controls.Add(main);
        Controls.Add(sidebar);
        Controls.Add(bottom);
        Controls.Add(header);
    }

    private void SetupBar(ProgressBar bar, int x, int y, Color color)
    {
        bar.Location = new Point(x, y);
        bar.Size = new Size(225, 18);
        bar.Minimum = 0; bar.Maximum = 100; bar.Style = ProgressBarStyle.Continuous;
        bar.ForeColor = color;
    }

    private void UpdateStats()
    {
        energyValue.Text = $"ENERGÍA  {cadete.Energia}/100";
        energyValue.ForeColor = Theme.Green;
        stabilityValue.Text = $"ESTABILIDAD  {cadete.Estabilidad}/100";
        stabilityValue.ForeColor = Theme.Purple;
        energyBar.Value = cadete.Energia;
        stabilityBar.Value = cadete.Estabilidad;
        status.Text = cadete.Energia < 30 || cadete.Estabilidad < 30 ? "ADVERTENCIA: RECURSOS BAJOS" :
            cadete.Energia >= 70 && cadete.Estabilidad >= 70 ? "SISTEMA ÓPTIMO" : "SISTEMA ESTABLE";
        resourceCount.Text = $"RECURSOS  {resources}/3";
    }

    private void FindBase()
    {
        for (int r=0;r<6;r++) for(int c=0;c<8;c++)
            if(realidad.Mapa[r,c]==2) { playerRow=r; playerCol=c; return; }
    }

    private void DrawMap()
    {
        mapPanel.Controls.Clear();
        for (int r=0;r<6;r++)
        for(int c=0;c<8;c++)
        {
            int rr=r, cc=c;
            var b = new Button {
                Location = new Point(18+c*72, 18+r*58),
                Size = new Size(64,50), FlatStyle=FlatStyle.Flat,
                Font=new Font("Segoe UI",15,FontStyle.Bold),
                Margin=Padding.Empty, Cursor=Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(54,67,94);
            b.Click += (_,_) => MoveTo(rr,cc);
            tiles[r,c]=b;
            mapPanel.Controls.Add(b);
        }
        RefreshTiles();
    }

    private void RefreshTiles()
    {
        for(int r=0;r<6;r++)
        for(int c=0;c<8;c++)
        {
            var b=tiles[r,c];
            if(r==playerRow && c==playerCol) { b.Text="◈"; b.BackColor=Theme.Cyan; b.ForeColor=Theme.Back; }
            else if(fallen[r,c]) { b.Text="╳"; b.BackColor=Color.FromArgb(8,10,18); b.ForeColor=Color.FromArgb(65,75,90); b.Enabled=false; }
            else if(collected[r,c]) { b.Text="·"; b.BackColor=Theme.Panel2; b.ForeColor=Color.Gray; b.Enabled=true; }
            else { b.Enabled=true; switch(realidad.Mapa[r,c])
            {
                case 0: b.Text="≈"; b.BackColor=Color.FromArgb(20,55,83); b.ForeColor=Theme.Cyan; break;
                case 1: b.Text="■"; b.BackColor=Color.FromArgb(44,58,72); b.ForeColor=Color.LightGray; break;
                case 2: b.Text="⌂"; b.BackColor=Color.FromArgb(29,75,64); b.ForeColor=Theme.Green; break;
                case 3: b.Text="✦"; b.BackColor=Color.FromArgb(82,69,35); b.ForeColor=Theme.Yellow; break;
                case 4: b.Text="!"; b.BackColor=Color.FromArgb(85,38,58); b.ForeColor=Theme.Red; break;
            } }
        }
        resourceCount.Text=$"RECURSOS  {resources}/3";
    }

    private void HandleMovement(object? sender, KeyEventArgs e)
    {
        int r=playerRow, c=playerCol;
        switch(e.KeyCode)
        {
            case Keys.Up: case Keys.W: r--; break;
            case Keys.Down: case Keys.S: r++; break;
            case Keys.Left: case Keys.A: c--; break;
            case Keys.Right: case Keys.D: c++; break;
            default: return;
        }
        e.Handled=true;
        MoveTo(r,c);
    }

    private void MoveTo(int r, int c)
    {
        if(r<0 || r>=6 || c<0 || c>=8) return;
        if(Math.Abs(r-playerRow)+Math.Abs(c-playerCol)>1) { AddStory("Movimiento inválido: avanza una casilla por vez."); return; }
        int cell=realidad.Mapa[r,c];
        if(fallen[r,c]) { AddStory("IRIS: el piso de esta casilla colapsó. Ruta perdida."); return; }
        if(cell==0) { AddStory("IRIS: zona acuática. Ruta bloqueada."); return; }
        int oldRow=playerRow, oldCol=playerCol;
        playerRow=r; playerCol=c;
        if(cell==3 && !collected[r,c])
        {
            collected[r,c]=true; resources++;
            cadete.GastarEnergia(5);
            AddStory("RECURSO RECUPERADO. Energía -5.");
            if(resources>=3) AddStory("MISIÓN COMPLETADA. Objetivo de recursos alcanzado.");
        }
        else if(cell==4)
        {
            cadete.ReducirEstabilidad(5);
            AddStory("ANOMALÍA DETECTADA. Estabilidad -5.");
        }
        if(!(oldRow==r && oldCol==c) && realidad.Mapa[oldRow,oldCol]!=2) { fallen[oldRow,oldCol]=true; AddStory("COLAPSO: el suelo detrás de ti se desintegró."); }
        UpdateStats(); RefreshTiles(); SaveSafe();
    }

    private void ExploreNotice()
    {
        if(cadete.Energia>=40 && cadete.Estabilidad>=60)
        {
            cadete.GastarEnergia(15); cadete.ReducirEstabilidad(5);
            AddStory("Exploración segura completada. Energía -15, estabilidad -5.");
        }
        else if(cadete.Energia>=15 && cadete.Estabilidad>=30)
        {
            cadete.GastarEnergia(15); cadete.ReducirEstabilidad(10);
            AddStory("Exploración inestable. Energía -15, estabilidad -10.");
        }
        else AddStory("Exploración rechazada: recursos insuficientes.");
        UpdateStats(); SaveSafe();
    }

    private void Analyze()
    {
        if(cadete.Energia<10) { AddStory("Energía insuficiente para analizar."); return; }
        cadete.GastarEnergia(10);
        if(cadete.Estabilidad<=60) { cadete.AumentarEstabilidad(15); AddStory("Anomalía analizada. Estabilidad +15."); }
        else AddStory("Análisis completo. No se detectaron anomalías importantes.");
        UpdateStats(); SaveSafe();
    }

    private void ChangeReality()
    {
        var options=Realidad.Catalogo();
        var choice=MessageBox.Show("¿Cambiar a IRIS-12? Pulsa Sí para IRIS-12, No para IRIS-21 o Cancelar para mantener la realidad.",
            "NEXUS // Selección de realidad", MessageBoxButtons.YesNoCancel);
        if(choice==DialogResult.Cancel) return;
        string code=choice==DialogResult.Yes?"IRIS-12":"IRIS-21";
        realidad=options.First(x=>x.Codigo==code);
        cadete.Realidad=realidad.Codigo;
        playerRow=0; playerCol=0; resources=0; collected=new bool[6,8]; fallen=new bool[6,8];
        FindBase();
        realityTitle.Text=$"{realidad.Codigo}  //  {realidad.Nombre}";
        AddStory($"Portal estable. Ingresando a {realidad.Codigo}...");
        DrawMap(); SaveSafe();
    }

    private void Save()
    {
        cadete.Realidad=realidad.Codigo;
        repo.GuardarEstado(cadete,partidaId,realidad.Codigo,playerRow,playerCol,resources);
    }

    private void SaveSafe()
    {
        try { Save(); status.Text="PARTIDA GUARDADA EN SQL"; }
        catch(Exception ex) { MessageBox.Show("No se pudo guardar en SQL Server:\n"+ex.Message,"NEXUS // Guardado"); }
    }

    private void AddStory(string message)
    {
        story.Text = ">> " + message + "\n\n" + story.Text;
        if(story.Text.Length>1200) story.Text=story.Text[..1200];
    }

    private void ShowCadets()
    {
        try
        {
            var lines=repo.ObtenerCadetes();
            MessageBox.Show(lines.Count==0?"No hay cadetes registrados.":string.Join("\n",lines),
                "NEXUS // Cadetes registrados");
        }
        catch(Exception ex) { MessageBox.Show(ex.Message,"NEXUS // SQL"); }
    }
}
