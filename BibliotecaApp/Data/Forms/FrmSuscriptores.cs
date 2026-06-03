using BibliotecaApp.Models;

namespace BibliotecaApp.Forms
{
    public class FrmSuscriptores : Form
    {
        private DataGridView grid = null!;
        private TextBox txtDocumento = null!;
        private TextBox txtNombre = null!;
        private TextBox txtDireccion = null!;
        private Button btnAgregar = null!;
        private Button btnActualizar = null!;
        private Button btnEliminar = null!;
        private Button btnLimpiar = null!;
        private Label lblStatus = null!;

        private string? _editDoc = null;

        public FrmSuscriptores()
        {
            InitializeComponent();
            CargarGrid();
        }

        private void InitializeComponent()
        {
            Text = "Gestión de Suscriptores";
            Size = new Size(820, 560);
            MinimumSize = new Size(820, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Styles.BgLight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Styles.BgDark };
            header.Paint += (s, e) =>
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, header.Height - 3, header.Width, 3);
            var lblTitH = Styles.MakeLabel("👤  Gestión de Suscriptores", Styles.FontTitle, Styles.AccentGold);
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

            var lDoc = Styles.MakeLabel("Documento", Styles.FontBold); lDoc.Location = new Point(px, py);
            txtDocumento = Styles.MakeTextBox(220); txtDocumento.Location = new Point(px, py + 20); py += 58;

            var lNom = Styles.MakeLabel("Nombre", Styles.FontBold); lNom.Location = new Point(px, py);
            txtNombre = Styles.MakeTextBox(220); txtNombre.Location = new Point(px, py + 20); py += 58;

            var lDir = Styles.MakeLabel("Dirección", Styles.FontBold); lDir.Location = new Point(px, py);
            txtDireccion = Styles.MakeTextBox(220); txtDireccion.Location = new Point(px, py + 20); py += 68;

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
            { lDoc, txtDocumento, lNom, txtNombre, lDir, txtDireccion,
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
            var lista = Suscriptor.ObtenerTodos();
            grid.DataSource = lista.Select(s => new
            {
                Documento = s.Documento,
                Nombre = s.Nombre,
                Dirección = s.Direccion
            }).ToList();
            lblStatus.Text = $"{lista.Count} suscriptor(es) registrado(s).";
        }

        private void Grid_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];
            _editDoc = row.Cells[0].Value?.ToString() ?? "";
            txtDocumento.Text = _editDoc;
            txtNombre.Text = row.Cells[1].Value?.ToString() ?? "";
            txtDireccion.Text = row.Cells[2].Value?.ToString() ?? "";
            txtDocumento.ReadOnly = true;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            { MsgError("El documento es obligatorio."); return false; }
            return true;
        }

        private void Agregar()
        {
            if (!ValidarCampos()) return;
            try
            {
                Suscriptor.Insertar(new Suscriptor
                {
                    Documento = txtDocumento.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                });
                MsgOk("Suscriptor registrado."); Limpiar(); CargarGrid();
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        private void Actualizar()
        {
            if (_editDoc == null) { MsgError("Seleccione un suscriptor de la tabla."); return; }
            try
            {
                Suscriptor.Actualizar(new Suscriptor
                {
                    Documento = _editDoc,
                    Nombre = txtNombre.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                });
                MsgOk("Suscriptor actualizado."); Limpiar(); CargarGrid();
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        private void Eliminar()
        {
            if (_editDoc == null) { MsgError("Seleccione un suscriptor de la tabla."); return; }
            if (Suscriptor.ExistePrestamo(_editDoc))
            { MsgError("No se puede eliminar: el suscriptor tiene préstamos asociados."); return; }
            if (MessageBox.Show("¿Eliminar este suscriptor?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { Suscriptor.Eliminar(_editDoc); MsgOk("Suscriptor eliminado."); Limpiar(); CargarGrid(); }
                catch (Exception ex) { MsgError(ex.Message); }
            }
        }

        private void Limpiar()
        {
            txtDocumento.Clear(); txtNombre.Clear(); txtDireccion.Clear();
            txtDocumento.ReadOnly = false;
            _editDoc = null;
            lblStatus.ForeColor = Styles.AccentGreen;
        }

        private void MsgOk(string msg) { lblStatus.ForeColor = Styles.Success; lblStatus.Text = "✔ " + msg; }
        private void MsgError(string msg) { MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
