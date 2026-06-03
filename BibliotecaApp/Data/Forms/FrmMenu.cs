namespace BibliotecaApp.Forms
{
    public class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Biblioteca — Menú Principal";
            Size = new Size(900, 620);
            MinimumSize = new Size(900, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Styles.BgDark;
            FormBorderStyle = FormBorderStyle.Sizable;

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Styles.BgMid
            };
            header.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, header.Height - 3, header.Width, 3);
            };

            var lblH = new Label
            {
                Text = "📚  SISTEMA DE BIBLIOTECA",
                Font = Styles.FontTitle,
                ForeColor = Styles.AccentGold,
                AutoSize = true,
                Location = new Point(20, 16)
            };
            var lblUser = new Label
            {
                Text = "● Sesión activa",
                Font = Styles.FontSmall,
                ForeColor = Styles.AccentGreen,
                AutoSize = true,
                Location = new Point(22, 44)
            };
            header.Controls.AddRange(new Control[] { lblH, lblUser });

            var sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Styles.BgMid,
                Padding = new Padding(0, 20, 0, 0)
            };

            var lblGestion = MakeSectionLabel("GESTIONAR");
            var btnLibros = MakeSideBtn("📖  Libros", () => Abrir(new FrmLibros()));
            var btnSusc = MakeSideBtn("👤  Suscriptores", () => Abrir(new FrmSuscriptores()));
            var btnPrest = MakeSideBtn("🔁  Préstamos", () => Abrir(new FrmPrestamos()));
            var lblInf = MakeSectionLabel("INFORMES");
            var btnInf = MakeSideBtn("📋  Préstamos Vigentes", () => Abrir(new FrmInforme()));
            var btnSalir = MakeSideBtn("⛔  Salir", Salir, Styles.Danger);

            int sy = 20;
            lblGestion.Location = new Point(16, sy); sy += 28;
            btnLibros.Location = new Point(0, sy); sy += 42;
            btnSusc.Location = new Point(0, sy); sy += 42;
            btnPrest.Location = new Point(0, sy); sy += 60;
            lblInf.Location = new Point(16, sy); sy += 28;
            btnInf.Location = new Point(0, sy); sy += 60;

            btnSalir.Dock = DockStyle.Bottom;

            sidebar.Controls.AddRange(new Control[]
            { lblGestion, btnLibros, btnSusc, btnPrest, lblInf, btnInf, btnSalir });

            var content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Styles.BgLight,
                Padding = new Padding(40)
            };

            var pnlWelcome = new Panel
            {
                Size = new Size(500, 300),
                Location = new Point(60, 80),
                BackColor = Color.Transparent
            };

            var lblBienvenido = new Label
            {
                Text = "Bienvenido al Sistema",
                Font = new Font("Georgia", 22f, FontStyle.Bold),
                ForeColor = Styles.BgDark,
                AutoSize = true,
                Location = new Point(0, 0)
            };
            var lblDesc = new Label
            {
                Text = "Seleccione una opción del menú lateral para comenzar.\n\n" +
                       "• Gestionar → Libros, Suscriptores, Préstamos\n" +
                       "• Informes → Préstamos vigentes\n" +
                       "• Salir → Cierra la sesión y la aplicación",
                Font = new Font("Segoe UI", 11f),
                ForeColor = Styles.TextMuted,
                AutoSize = false,
                Size = new Size(500, 200),
                Location = new Point(0, 60)
            };

            pnlWelcome.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(Styles.AccentGold, 3), 0, 46, 480, 46);
            };

            pnlWelcome.Controls.AddRange(new Control[] { lblBienvenido, lblDesc });
            content.Controls.Add(pnlWelcome);

            var vline = new Panel
            {
                Dock = DockStyle.Left,
                Width = 3,
                BackColor = Styles.AccentGold
            };

            Controls.AddRange(new Control[] { content, vline, sidebar, header });
        }

        private Label MakeSectionLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Styles.AccentGold,
                AutoSize = true
            };
        }

        private Button MakeSideBtn(string text, Action onClick, Color? bg = null)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = bg ?? Styles.BgMid,
                ForeColor = Styles.TextLight,
                Font = new Font("Segoe UI", 10f),
                Size = new Size(230, 42),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
            Color hoverColor = bg.HasValue
                ? Color.FromArgb(Math.Min(bg.Value.R + 20, 255), Math.Min(bg.Value.G + 20, 255), Math.Min(bg.Value.B + 20, 255))
                : Color.FromArgb(65, 78, 58);

            btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
            btn.MouseLeave += (s, e) => btn.BackColor = bg ?? Styles.BgMid;
            btn.Click += (s, e) => onClick();
            return btn;
        }

        private void Abrir(Form frm)
        {
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog(this);
        }

        private void Salir()
        {
            if (MessageBox.Show("¿Desea cerrar sesión y salir?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}