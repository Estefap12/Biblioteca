namespace BibliotecaApp.Forms
{
    internal static class Styles
    {
        public static readonly Color BgDark = Color.FromArgb(30, 35, 28);
        public static readonly Color BgMid = Color.FromArgb(45, 52, 40);
        public static readonly Color BgLight = Color.FromArgb(245, 240, 228);
        public static readonly Color BgCard = Color.FromArgb(255, 253, 245);
        public static readonly Color AccentGold = Color.FromArgb(196, 155, 70);
        public static readonly Color AccentGreen = Color.FromArgb(78, 120, 72);
        public static readonly Color TextDark = Color.FromArgb(28, 22, 14);
        public static readonly Color TextLight = Color.FromArgb(245, 240, 228);
        public static readonly Color TextMuted = Color.FromArgb(120, 110, 90);
        public static readonly Color Danger = Color.FromArgb(180, 60, 50);
        public static readonly Color DangerHover = Color.FromArgb(210, 80, 65);
        public static readonly Color Success = Color.FromArgb(60, 130, 80);
        public static readonly Color GridHeader = Color.FromArgb(55, 65, 48);

        public static readonly Font FontTitle = new("Georgia", 18f, FontStyle.Bold);
        public static readonly Font FontSubtitle = new("Georgia", 13f, FontStyle.Italic);
        public static readonly Font FontLabel = new("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font FontBold = new("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontBtn = new("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font FontSmall = new("Segoe UI", 8.5f);
        public static readonly Font FontMono = new("Consolas", 9f);

        public static Button MakeButton(string text, Color back, Color fore, int w = 110, int h = 34)
        {
            return new Button
            {
                Text = text,
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = FontBtn,
                Size = new Size(w, h),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        public static TextBox MakeTextBox(int w = 250)
        {
            return new TextBox
            {
                BackColor = BgCard,
                ForeColor = TextDark,
                BorderStyle = BorderStyle.FixedSingle,
                Font = FontLabel,
                Width = w
            };
        }

        public static Label MakeLabel(string text, Font? font = null, Color? color = null)
        {
            return new Label
            {
                Text = text,
                Font = font ?? FontLabel,
                ForeColor = color ?? TextDark,
                AutoSize = true
            };
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = BgLight;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(210, 205, 190);
            grid.DefaultCellStyle.BackColor = BgCard;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.Font = FontLabel;
            grid.DefaultCellStyle.SelectionBackColor = AccentGreen;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 234, 220);
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextLight;
            grid.ColumnHeadersDefaultCellStyle.Font = FontBold;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            grid.ColumnHeadersHeight = 32;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false;
        }
    }
}