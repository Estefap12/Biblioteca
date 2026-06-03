using BibliotecaApp.Models;

namespace BibliotecaApp.Forms
{
    public class FrmLogin : Form
    {
        private TextBox txtUsuario = null!;
        private TextBox txtPassword = null!;
        private Button btnIngresar = null!;
        private Label lblError = null!;
        private int intentos = 0;

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Biblioteca — Iniciar Sesión";
            Size = new Size(440, 560);
            MinimumSize = new Size(440, 560);
            MaximumSize = new Size(440, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Styles.BgDark;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var top = new Panel
            {
                Dock = DockStyle.Top,
                Height = 8,
                BackColor = Styles.AccentGold
            };

            var lblIcon = new Label
            {
                Text = "📚",
                Font = new Font("Segoe UI Emoji", 48f),
                ForeColor = Styles.AccentGold,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.None,
                Size = new Size(440, 90),
                Location = new Point(0, 30)
            };

            var lblTitulo = new Label
            {
                Text = "BIBLIOTECA",
                Font = Styles.FontTitle,
                ForeColor = Styles.AccentGold,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(440, 36),
                Location = new Point(0, 128)
            };

            var lblSub = new Label
            {
                Text = "Sistema de Gestión",
                Font = Styles.FontSubtitle,
                ForeColor = Styles.TextMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(440, 24),
                Location = new Point(0, 165)
            };

            var card = new Panel
            {
                BackColor = Styles.BgLight,
                Size = new Size(320, 240),
                Location = new Point(60, 210),
            };
            card.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(Styles.AccentGold), 0, 0, 4, card.Height);
            };

            int px = 24, py = 24;

            var lblU = Styles.MakeLabel("Usuario", Styles.FontBold, Styles.TextDark);
            lblU.Location = new Point(px, py);
            txtUsuario = Styles.MakeTextBox(272);
            txtUsuario.Location = new Point(px, py + 20);

            py += 62;
            var lblP = Styles.MakeLabel("Contraseña", Styles.FontBold, Styles.TextDark);
            lblP.Location = new Point(px, py);
            txtPassword = Styles.MakeTextBox(272);
            txtPassword.PasswordChar = '●';
            txtPassword.Location = new Point(px, py + 20);
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Ingresar(); };

            py += 62;
            lblError = new Label
            {
                Text = "",
                ForeColor = Styles.Danger,
                Font = Styles.FontSmall,
                Size = new Size(272, 20),
                Location = new Point(px, py)
            };

            py += 22;
            btnIngresar = Styles.MakeButton("INGRESAR", Styles.AccentGreen, Color.White, 272, 38);
            btnIngresar.Location = new Point(px, py);
            btnIngresar.Click += (s, e) => Ingresar();

            card.Controls.AddRange(new Control[] { lblU, txtUsuario, lblP, txtPassword, lblError, btnIngresar });

            var lblCopy = new Label
            {
                Text = "© 2024 Sistema Biblioteca",
                Font = Styles.FontSmall,
                ForeColor = Styles.TextMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(440, 20),
                Location = new Point(0, 470)
            };

            Controls.AddRange(new Control[] { top, lblIcon, lblTitulo, lblSub, card, lblCopy });
            ActiveControl = txtUsuario;
        }

        private void Ingresar()
        {
            lblError.Text = "";
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "⚠ Complete todos los campos.";
                return;
            }

            try
            {
                if (Usuario.Autenticar(usuario, password))
                {
                    var menu = new FrmMenu();
                    menu.Show();
                    Hide();
                    menu.FormClosed += (s, e) => Close();
                }
                else
                {
                    intentos++;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    lblError.Text = $"⚠ Usuario o contraseña incorrectos. (Intento {intentos})";
                    if (intentos >= 3)
                    {
                        MessageBox.Show("Demasiados intentos fallidos. La aplicación se cerrará.",
                            "Acceso bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Application.Exit();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de conexión:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}