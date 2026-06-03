using BibliotecaApp.Models;

namespace BibliotecaApp.Forms
{
    public class FrmInforme : Form
    {
        private DataGridView grid = null!;
        private Label lblTotal = null!;

        public FrmInforme()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void InitializeComponent()
        {
            Text = "Informe — Préstamos Vigentes";
            Size = new Size(720, 560);
            MinimumSize = new Size(720, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Styles.BgLight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Styles.BgDark };
            header.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, header.Height - 3, header.Width, 3);
                e.Graphics.DrawLine(new Pen(Color.FromArgb(80, Styles.AccentGold), 1), 16, 54, header.Width - 16, 54);
            };

            var lblTit = new Label
            {
                Text = "📋  INFORME DE PRÉSTAMOS VIGENTES",
                Font = Styles.FontTitle,
                ForeColor = Styles.AccentGold,
                AutoSize = true,
                Location = new Point(16, 12)
            };
            var lblSub = new Label
            {
                Text = "Suscriptores con libros sin fecha de devolución registrada",
                Font = Styles.FontSubtitle,
                ForeColor = Styles.TextMuted,
                AutoSize = true,
                Location = new Point(18, 46)
            };
            header.Controls.AddRange(new Control[] { lblTit, lblSub });

            grid = new DataGridView
            {
                Size = new Size(680, 380),
                Location = new Point(16, 92)
            };
            Styles.StyleGrid(grid);

            var pnlBottom = new Panel
            {
                Size = new Size(680, 54),
                Location = new Point(16, 478),
                BackColor = Styles.BgDark
            };
            pnlBottom.Paint += (s, e) =>
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, 0, 4, pnlBottom.Height);

            lblTotal = new Label
            {
                Font = Styles.FontBold,
                ForeColor = Styles.AccentGold,
                AutoSize = true,
                Location = new Point(16, 16)
            };

            var btnActualizar = Styles.MakeButton("↻ Actualizar", Styles.AccentGreen, Color.White, 110, 30);
            btnActualizar.Location = new Point(554, 12);
            btnActualizar.Click += (s, e) => CargarDatos();

            pnlBottom.Controls.AddRange(new Control[] { lblTotal, btnActualizar });

            Controls.AddRange(new Control[] { header, grid, pnlBottom });
        }

        private void CargarDatos()
        {
            var lista = Prestamo.ObtenerVigentes();

            grid.DataSource = lista.Select(p => new
            {
                Suscriptor = p.NombreSuscriptor,
                Libro = p.TituloLibro,
                FechaPréstamo = p.FechaPrestamo.ToShortDateString(),
                Estado = "Vigente"
            }).ToList();

            grid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == 3 && e.RowIndex >= 0)
                {
                    e.CellStyle.ForeColor = Styles.Danger;
                    e.CellStyle.Font = Styles.FontBold;
                    e.FormattingApplied = true;
                }
            };

            lblTotal.Text = lista.Count > 0
                ? $"Total préstamos vigentes: {lista.Count}"
                : "No hay préstamos vigentes actualmente.";
        }
    }
}