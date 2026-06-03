using BibliotecaApp.Models;

namespace BibliotecaApp.Forms
{
    public class FrmPrestamos : Form
    {
        private DataGridView grid = null!;
        private ComboBox cmbSuscriptor = null!;
        private ComboBox cmbLibro = null!;
        private DateTimePicker dtpPrestamo = null!;
        private CheckBox chkDevuelto = null!;
        private DateTimePicker dtpDevolucion = null!;
        private Button btnAgregar = null!;
        private Button btnActualizar = null!;
        private Button btnEliminar = null!;
        private Button btnLimpiar = null!;
        private Label lblStatus = null!;

        private int? _editCodLibro = null;
        private DateTime? _editFechaPre = null;

        public FrmPrestamos()
        {
            InitializeComponent();
            CargarCombos();
            CargarGrid();
        }

        private void InitializeComponent()
        {
            Text = "Gestión de Préstamos";
            Size = new Size(900, 580);
            MinimumSize = new Size(900, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Styles.BgLight;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Styles.BgDark };
            header.Paint += (s, e) =>
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, header.Height - 3, header.Width, 3);
            var lblH = Styles.MakeLabel("🔁  Gestión de Préstamos", Styles.FontTitle, Styles.AccentGold);
            lblH.Location = new Point(16, 12);
            header.Controls.Add(lblH);

            var pnlForm = new Panel
            {
                Size = new Size(300, 490),
                Location = new Point(10, 68),
                BackColor = Styles.BgCard
            };
            pnlForm.Paint += (s, e) =>
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, 0, 4, pnlForm.Height);

            int py = 14, px = 22;

            var lS = Styles.MakeLabel("Suscriptor", Styles.FontBold); lS.Location = new Point(px, py);
            cmbSuscriptor = new ComboBox
            {
                Width = 254,
                Location = new Point(px, py + 18),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Styles.FontLabel,
                BackColor = Styles.BgCard
            };
            py += 54;

            var lL = Styles.MakeLabel("Libro", Styles.FontBold); lL.Location = new Point(px, py);
            cmbLibro = new ComboBox
            {
                Width = 254,
                Location = new Point(px, py + 18),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Styles.FontLabel,
                BackColor = Styles.BgCard
            };
            py += 54;

            var lFP = Styles.MakeLabel("Fecha de Préstamo", Styles.FontBold); lFP.Location = new Point(px, py);
            dtpPrestamo = new DateTimePicker
            {
                Width = 254,
                Location = new Point(px, py + 18),
                Format = DateTimePickerFormat.Short,
                Font = Styles.FontLabel
            };
            py += 54;

            chkDevuelto = new CheckBox
            {
                Text = "Registrar devolución",
                Font = Styles.FontLabel,
                Location = new Point(px, py),
                AutoSize = true
            };
            py += 24;

            var lFD = Styles.MakeLabel("Fecha de Devolución", Styles.FontBold); lFD.Location = new Point(px, py);
            dtpDevolucion = new DateTimePicker
            {
                Width = 254,
                Location = new Point(px, py + 18),
                Format = DateTimePickerFormat.Short,
                Font = Styles.FontLabel,
                Enabled = false
            };
            chkDevuelto.CheckedChanged += (s, e) => dtpDevolucion.Enabled = chkDevuelto.Checked;
            py += 54;

            btnAgregar = Styles.MakeButton("➕ Agregar", Styles.AccentGreen, Color.White, 254, 32);
            btnActualizar = Styles.MakeButton("✏ Actualizar", Styles.AccentGold, Color.White, 254, 32);
            btnEliminar = Styles.MakeButton("🗑 Eliminar", Styles.Danger, Color.White, 254, 32);
            btnLimpiar = Styles.MakeButton("✖ Limpiar", Styles.BgMid, Color.White, 254, 28);

            btnAgregar.Location = new Point(px, py); py += 36;
            btnActualizar.Location = new Point(px, py); py += 36;
            btnEliminar.Location = new Point(px, py); py += 36;
            btnLimpiar.Location = new Point(px, py);

            btnAgregar.Click += (s, e) => Agregar();
            btnActualizar.Click += (s, e) => Actualizar();
            btnEliminar.Click += (s, e) => Eliminar();
            btnLimpiar.Click += (s, e) => Limpiar();

            pnlForm.Controls.AddRange(new Control[]
            { lS, cmbSuscriptor, lL, cmbLibro, lFP, dtpPrestamo,
              chkDevuelto, lFD, dtpDevolucion,
              btnAgregar, btnActualizar, btnEliminar, btnLimpiar });

            grid = new DataGridView { Size = new Size(566, 460), Location = new Point(320, 68) };
            Styles.StyleGrid(grid);
            grid.CellClick += Grid_CellClick;

            lblStatus = new Label
            {
                Size = new Size(566, 22),
                Location = new Point(320, 532),
                Font = Styles.FontSmall,
                ForeColor = Styles.AccentGreen
            };

            Controls.AddRange(new Control[] { header, pnlForm, grid, lblStatus });
        }

        private void CargarCombos()
        {
            var susc = Suscriptor.ObtenerTodos();
            cmbSuscriptor.DataSource = susc;
            cmbSuscriptor.DisplayMember = "Nombre";
            cmbSuscriptor.ValueMember = "Documento";

            var libros = Libro.ObtenerTodos();
            cmbLibro.DataSource = libros;
            cmbLibro.DisplayMember = "Titulo";
            cmbLibro.ValueMember = "Codigo";
        }

        private void CargarGrid()
        {
            var lista = Prestamo.ObtenerTodos();
            grid.DataSource = lista.Select(p => new
            {
                Suscriptor = p.NombreSuscriptor,
                Libro = p.TituloLibro,
                Prestamo = p.FechaPrestamo.ToShortDateString(),
                Devolución = p.FechaDevolucion.HasValue ? p.FechaDevolucion.Value.ToShortDateString() : "Vigente",
                _CodLibro = p.CodigoLibro,
                _FechaPre = p.FechaPrestamo,
                _DocSusc = p.DocSuscriptor
            }).ToList();

            if (grid.Columns.Count > 0)
                foreach (DataGridViewColumn col in grid.Columns)
                    if (col.Name.StartsWith("_")) col.Visible = false;

            lblStatus.Text = $"{lista.Count} préstamo(s) registrado(s).";
        }

        private void Grid_CellClick(object? s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = grid.Rows[e.RowIndex];

            _editCodLibro = (int)row.Cells["_CodLibro"].Value;
            _editFechaPre = (DateTime)row.Cells["_FechaPre"].Value;
            string docSusc = row.Cells["_DocSusc"].Value?.ToString() ?? "";

            foreach (Suscriptor s2 in cmbSuscriptor.Items)
                if (s2.Documento == docSusc) { cmbSuscriptor.SelectedItem = s2; break; }
            foreach (Libro l in cmbLibro.Items)
                if (l.Codigo == _editCodLibro) { cmbLibro.SelectedItem = l; break; }

            dtpPrestamo.Value = _editFechaPre.Value;

            string devStr = row.Cells["Devolución"].Value?.ToString() ?? "Vigente";
            if (devStr != "Vigente" && DateTime.TryParse(devStr, out DateTime fd))
            {
                chkDevuelto.Checked = true;
                dtpDevolucion.Value = fd;
            }
            else
            {
                chkDevuelto.Checked = false;
            }

            cmbLibro.Enabled = false;
            dtpPrestamo.Enabled = false;
        }

        private void Agregar()
        {
            if (cmbSuscriptor.SelectedItem == null || cmbLibro.SelectedItem == null)
            { MsgError("Seleccione suscriptor y libro."); return; }
            try
            {
                var p = new Prestamo
                {
                    DocSuscriptor = ((Suscriptor)cmbSuscriptor.SelectedItem).Documento,
                    CodigoLibro = ((Libro)cmbLibro.SelectedItem).Codigo,
                    FechaPrestamo = dtpPrestamo.Value.Date,
                    FechaDevolucion = chkDevuelto.Checked ? dtpDevolucion.Value.Date : null
                };
                Prestamo.Insertar(p);
                MsgOk("Préstamo registrado."); Limpiar(); CargarGrid();
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        private void Actualizar()
        {
            if (_editCodLibro == null) { MsgError("Seleccione un préstamo de la tabla."); return; }
            try
            {
                var p = new Prestamo
                {
                    DocSuscriptor = ((Suscriptor)cmbSuscriptor.SelectedItem!).Documento,
                    CodigoLibro = _editCodLibro.Value,
                    FechaPrestamo = _editFechaPre!.Value,
                    FechaDevolucion = chkDevuelto.Checked ? dtpDevolucion.Value.Date : null
                };
                Prestamo.Actualizar(p, _editCodLibro.Value, _editFechaPre!.Value);
                MsgOk("Préstamo actualizado."); Limpiar(); CargarGrid();
            }
            catch (Exception ex) { MsgError(ex.Message); }
        }

        private void Eliminar()
        {
            if (_editCodLibro == null) { MsgError("Seleccione un préstamo de la tabla."); return; }
            if (MessageBox.Show("¿Eliminar este préstamo?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { Prestamo.Eliminar(_editCodLibro.Value, _editFechaPre!.Value); MsgOk("Préstamo eliminado."); Limpiar(); CargarGrid(); }
                catch (Exception ex) { MsgError(ex.Message); }
            }
        }

        private void Limpiar()
        {
            cmbSuscriptor.SelectedIndex = 0;
            cmbLibro.SelectedIndex = 0;
            dtpPrestamo.Value = DateTime.Today;
            chkDevuelto.Checked = false;
            cmbLibro.Enabled = true;
            dtpPrestamo.Enabled = true;
            _editCodLibro = null;
            _editFechaPre = null;
            lblStatus.ForeColor = Styles.AccentGreen;
        }

        private void MsgOk(string msg) { lblStatus.ForeColor = Styles.Success; lblStatus.Text = "✔ " + msg; }
        private void MsgError(string msg) { MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
}
