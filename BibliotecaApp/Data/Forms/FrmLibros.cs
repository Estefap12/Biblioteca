using BibliotecaApp.Models;

namespace BibliotecaApp.Forms
{
    public class FrmLibros : Form
    {
        private DataGridView grid = null!;
        private TextBox txtCodigo = null!;
        private TextBox txtTitulo = null!;
        private TextBox txtAutor = null!;
        private Button btnAgregar = null!;
        private Button btnActualizar = null!;
        private Button btnEliminar = null!;
        private Button btnLimpiar = null!;
        private Label lblStatus = null!;

        private int? _editCode = null;

        public FrmLibros()
        {
            InitializeComponent();
            CargarGrid();
        }

        private void InitializeComponent()
        {
            Text = "Gestión de Libros";
            Size = new Size(820, 560);
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Styles.BgLight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Styles.BgDark };
            header.Paint += (s, e) =>
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, header.Height - 3, header.Width, 3);
            var lblTitH = Styles.MakeLabel("📖  Gestión de Libros", Styles.FontTitle, Styles.AccentGold);
            lblTitH.Location = new Point(16, 12);
            header.Controls.Add(lblTitH);

            var pnlForm = new Panel
            {
                Size = new Size(280, 460),
                Location = new Point(16, 72),
                BackColor = Styles.BgCard
            };
            pnlForm.Paint += (s, e) =>
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, 0, 4, pnlForm.Height);

            int py = 20, px = 24;

            var lCod = Styles.MakeLabel("Código", Styles.FontBold); lCod.Location = new Point(px, py);
            txtCodigo = Styles.MakeTextBox(220); txtCodigo.Location = new Point(px, py + 20); py += 58;

            var lTit = Styles.MakeLabel("Título", Styles.FontBold); lTit.Location = new Point(px, py);
            txtTitulo = Styles.MakeTextBox(220); txtTitulo.Location = new Point(px, py + 20); py += 58;

            var lAut = Styles.MakeLabel("Autor", Styles.FontBold); lAut.Location = new Point(px, py);
            txtAutor = Styles.MakeTextBox(220); txtAutor.Location = new Point(px, py + 20); py += 68;

            btnAgregar = Styles.MakeButton("➕ Agregar", Styles.AccentGreen, Color.White, 220, 34);
            btnActualizar = Styles.MakeButton("✏ Actualizar", Styles.AccentGold, Color.White, 220, 34);
            btnEliminar = Styles.MakeButton("🗑 Eliminar", Styles.Danger, Color.White, 220, 34);
            btnLimpiar = Styles.MakeButton("✖ Limpiar", Styles.BgMid, Color.White, 220, 30);

            btnAgregar.Location = new Point(px, py); py += 40;
            btnActualizar.Location = new Point(px, py); py += 40;
            btnEliminar.Location = new Point(px, py); py += 40;
            btnLimpiar.Location = new Point(px, py);

            btnAgregar.Click += (s, e) => Agregar();
            btnActualizar.Click += (s, e) => Actualizar();
            btnEliminar.Click += (s, e) => Eliminar();
            btnLimpiar.Click += (s, e) => Limpiar();

            pnlForm.Controls.AddRange(new Control[]
            { lCod, txtCodigo, lTit, txtTitulo, lAut, txtAutor,
              btnAgregar, btnActualizar, btnEliminar, btnLimpiar });

            grid = new DataGridView { Size = new Size(494, 430), Location = new Point(312, 72) };
            Styles.StyleGrid(grid);
            grid.CellClick += Grid_CellClick;

            lblStatus = new Label
            {
                Size = new Size(494, 22),
                Location = new Point(312, 506),
                Font = Styles.FontSmall,
                ForeColor = Styles.AccentGreen
            };

            Controls.AddRange(new Control[] { header, pnlForm, grid, lblStatus });
        }

        private void CargarGrid()
        {
            var lista = Libro.ObtenerTodos();
            grid.DataSource = lista.Select(l => new
            {
                Código = l.Codigo,
                Título = l.Titulo,
                Autor = l.Autor
            }).ToList();
            lblStatus.Text = $"{lista.Count} libro(s) registrado(s).";
        }

        private void Grid_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            _editCode = (int)row.Cells[0].Value;
            txtCodigo.Text = _editCode.ToString();
            txtTitulo.Text = row.Cells[1].Value?.ToString() ?? "";
            txtAutor.Text = row.Cells[2].Value?.ToString() ?? "";
            txtCodigo.ReadOnly = true;
        }

        private bool ValidarCampos(out int codigo)
        {
            codigo = 0;
            if (!int.TryParse(txtCodigo.Text.Trim(), out codigo) || codigo <= 0)
            { MsgError("El código debe ser un número entero positivo."); return false; }
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            { MsgError("El título es obligatorio."); return false; }
            if (string.IsNullOrWhiteSpace(txtAutor.Text))
            { MsgError("El autor es obligatorio."); return false; }
            return true;
        }

        private void Agregar()
        {
            if (!ValidarCampos(out int cod)) return;
            try
            {
                Libro.Insertar(new Libro { Codigo = cod, Titulo = txtTitulo.Text.Trim(), Autor = txtAutor.Text.Trim() });
                MsgOk("Libro registrado exitosamente.");
                Limpiar(); CargarGrid();
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        private void Actualizar()
        {
            if (_editCode == null) { MsgError("Seleccione un libro de la tabla."); return; }
            if (!ValidarCampos(out _)) return;
            try
            {
                Libro.Actualizar(new Libro { Codigo = _editCode.Value, Titulo = txtTitulo.Text.Trim(), Autor = txtAutor.Text.Trim() });
                MsgOk("Libro actualizado.");
                Limpiar(); CargarGrid();
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        private void Eliminar()
        {
            if (_editCode == null) { MsgError("Seleccione un libro de la tabla."); return; }
            if (Libro.ExistePrestamo(_editCode.Value))
            { MsgError("No se puede eliminar: el libro tiene préstamos asociados."); return; }
            if (MessageBox.Show("¿Eliminar este libro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { Libro.Eliminar(_editCode.Value); MsgOk("Libro eliminado."); Limpiar(); CargarGrid(); }
                catch (Exception ex) { MsgError(ex.Message); }
            }
        }

        private void Limpiar()
        {
            txtCodigo.Clear(); txtTitulo.Clear(); txtAutor.Clear();
            txtCodigo.ReadOnly = false;
            _editCode = null;
            lblStatus.ForeColor = Styles.AccentGreen;
            lblStatus.Text = "";
        }

        private void MsgOk(string msg) { lblStatus.ForeColor = Styles.Success; lblStatus.Text = "✔ " + msg; }
        private void MsgError(string msg) { MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
