namespace ArchivoHash
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ── Controles ────────────────────────────────────────────
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDescription;

        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnAddToGrid;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnRename;
        private System.Windows.Forms.Button btnShowProperties;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.Label lblFilesTitle;
        private System.Windows.Forms.DataGridView dgvFiles;

        private System.Windows.Forms.Label lblPropsTitle;
        private System.Windows.Forms.DataGridView dgvProperties;

        private System.Windows.Forms.Label lblHashInfo;
        private System.Windows.Forms.Panel pnlHashBadge;

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ────────────────────────────────────────────────────
            //  PALETA DE COLORES
            // ────────────────────────────────────────────────────
            var bg = System.Drawing.ColorTranslator.FromHtml("#F5F4F1");
            var surface = System.Drawing.Color.White;
            var border = System.Drawing.ColorTranslator.FromHtml("#E2E0D9");
            var textMain = System.Drawing.ColorTranslator.FromHtml("#1A1916");
            var textMuted = System.Drawing.ColorTranslator.FromHtml("#8C8A84");
            var accent = System.Drawing.ColorTranslator.FromHtml("#2A5BFF");
            var accentLt = System.Drawing.ColorTranslator.FromHtml("#EEF2FF");
            var danger = System.Drawing.ColorTranslator.FromHtml("#E5373A");
            var dangerLt = System.Drawing.ColorTranslator.FromHtml("#FFF1F1");

            var fontMain = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Regular);
            var fontLabel = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
            var fontMono = new System.Drawing.Font("Cascadia Code", 8.5f, System.Drawing.FontStyle.Regular);

            // ────────────────────────────────────────────────────
            //  FORM
            // ────────────────────────────────────────────────────
            this.Text = "Gestor de Archivos · Hash";
            this.Size = new System.Drawing.Size(860, 680);
            this.MinimumSize = new System.Drawing.Size(860, 680);
            this.BackColor = bg;
            this.Font = fontMain;
            this.ForeColor = textMain;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Padding = new System.Windows.Forms.Padding(20);

            // ────────────────────────────────────────────────────
            //  DIÁLOGOS
            // ────────────────────────────────────────────────────
            openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();

            // ────────────────────────────────────────────────────
            //  PANEL TOP (inputs)
            // ────────────────────────────────────────────────────
            pnlTop = new System.Windows.Forms.Panel
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(800, 90),
                BackColor = surface,
                Padding = new System.Windows.Forms.Padding(16)
            };
            AddRoundBorder(pnlTop, border);

            // Labels
            lblName = new System.Windows.Forms.Label
            {
                Text = "NOMBRE DEL ARCHIVO",
                Font = fontLabel,
                ForeColor = textMuted,
                Location = new System.Drawing.Point(16, 14),
                AutoSize = true
            };
            txtName = new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(16, 32),
                Size = new System.Drawing.Size(360, 30),
                Font = fontMain,
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                BackColor = bg,
                ForeColor = textMain,
                PlaceholderText = "ej. reporte_ventas.txt"
            };

            lblDescription = new System.Windows.Forms.Label
            {
                Text = "DESCRIPCIÓN",
                Font = fontLabel,
                ForeColor = textMuted,
                Location = new System.Drawing.Point(396, 14),
                AutoSize = true
            };
            txtDescription = new System.Windows.Forms.TextBox
            {
                Location = new System.Drawing.Point(396, 32),
                Size = new System.Drawing.Size(384, 30),
                Font = fontMain,
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                BackColor = bg,
                ForeColor = textMain,
                PlaceholderText = "Descripción breve…"
            };

            pnlTop.Controls.AddRange(new System.Windows.Forms.Control[]
                { lblName, txtName, lblDescription, txtDescription });

            // ────────────────────────────────────────────────────
            //  PANEL BOTONES
            // ────────────────────────────────────────────────────
            pnlButtons = new System.Windows.Forms.Panel
            {
                Location = new System.Drawing.Point(20, 122),
                Size = new System.Drawing.Size(800, 52),
                BackColor = System.Drawing.Color.Transparent
            };

            btnCreate = MakeButton("+ Crear", accent, System.Drawing.Color.White, 0);
            btnCreate.Click += btnCreate_Click;

            btnAddToGrid = MakeButton("↑ Agregar", surface, textMain, 110, border);
            btnAddToGrid.Click += btnAddToGrid_Click;

            btnOpen = MakeButton("⊙ Abrir", surface, textMain, 210, border);
            btnOpen.Click += btnOpen_Click;

            btnMove = MakeButton("→ Mover", surface, textMain, 300, border);
            btnMove.Click += btnMove_Click;

            btnCopy = MakeButton("⧉ Copiar", surface, textMain, 390, border);
            btnCopy.Click += btnCopy_Click;

            btnRename = MakeButton("✎ Renombrar", surface, textMuted, 480, border);
            btnRename.Click += btnRename_Click;

            btnShowProperties = MakeButton("ℹ Propiedades", surface, textMuted, 590, border);
            btnShowProperties.Width = 110;
            btnShowProperties.Click += btnShowProperties_Click;

            btnDelete = MakeButton("✕ Eliminar", dangerLt, danger, 710, border);
            btnDelete.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#FBCECE");
            btnDelete.Click += btnDelete_Click;

            pnlButtons.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                btnCreate, btnAddToGrid, btnOpen, btnMove,
                btnCopy, btnRename, btnShowProperties, btnDelete
            });

            // ────────────────────────────────────────────────────
            //  LABEL "ARCHIVOS INDEXADOS"
            // ────────────────────────────────────────────────────
            lblFilesTitle = new System.Windows.Forms.Label
            {
                Text = "ARCHIVOS INDEXADOS",
                Font = fontLabel,
                ForeColor = textMuted,
                Location = new System.Drawing.Point(20, 186),
                AutoSize = true
            };

            // ────────────────────────────────────────────────────
            //  DATAGRIDVIEW ARCHIVOS
            // ────────────────────────────────────────────────────
            dgvFiles = new System.Windows.Forms.DataGridView
            {
                Location = new System.Drawing.Point(20, 206),
                Size = new System.Drawing.Size(800, 200),
                BackgroundColor = surface,
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                GridColor = border,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect,
                Font = fontMain,
                AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
                CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
            };
            StyleGrid(dgvFiles, accent, accentLt, bg, textMuted, border);
            dgvFiles.SelectionChanged += dgvFiles_SelectionChanged;

            // ────────────────────────────────────────────────────
            //  PANEL BOTTOM (Propiedades + Badge hash)
            // ────────────────────────────────────────────────────
            lblPropsTitle = new System.Windows.Forms.Label
            {
                Text = "PROPIEDADES",
                Font = fontLabel,
                ForeColor = textMuted,
                Location = new System.Drawing.Point(20, 420),
                AutoSize = true
            };

            dgvProperties = new System.Windows.Forms.DataGridView
            {
                Location = new System.Drawing.Point(20, 440),
                Size = new System.Drawing.Size(490, 170),
                BackgroundColor = surface,
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                GridColor = border,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                Font = fontMain,
                AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill,
                CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
            };
            StyleGrid(dgvProperties, accent, accentLt, bg, textMuted, border);

            // Badge hash
            pnlHashBadge = new System.Windows.Forms.Panel
            {
                Location = new System.Drawing.Point(526, 440),
                Size = new System.Drawing.Size(294, 170),
                BackColor = accentLt
            };
            AddRoundBorder(pnlHashBadge, System.Drawing.ColorTranslator.FromHtml("#C5D2FF"));

            lblHashInfo = new System.Windows.Forms.Label
            {
                Text = "TABLA HASH ACTIVA\r\n\r\nDictionary<string, FileRecord>\r\n\r\nAcceso O(1) garantizado\r\nClave = nombre.ToLower()",
                Font = fontMono,
                ForeColor = accent,
                Location = new System.Drawing.Point(16, 16),
                Size = new System.Drawing.Size(262, 138),
                TextAlign = System.Drawing.ContentAlignment.TopLeft
            };
            pnlHashBadge.Controls.Add(lblHashInfo);

            // ────────────────────────────────────────────────────
            //  STATUS BAR
            // ────────────────────────────────────────────────────
            pnlStatus = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Bottom,
                Height = 32,
                BackColor = bg
            };
            lblStatus = new System.Windows.Forms.Label
            {
                Text = "● Listo · 0 archivos en índice hash",
                Font = fontMono,
                ForeColor = textMuted,
                Dock = System.Windows.Forms.DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Padding = new System.Windows.Forms.Padding(10, 0, 0, 0)
            };
            pnlStatus.Controls.Add(lblStatus);

            // ────────────────────────────────────────────────────
            //  AGREGAR AL FORM
            // ────────────────────────────────────────────────────
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                pnlTop, pnlButtons,
                lblFilesTitle, dgvFiles,
                lblPropsTitle, dgvProperties,
                pnlHashBadge, pnlStatus
            });
        }

        // ────────────────────────────────────────────────────────
        //  HELPERS DE ESTILO
        // ────────────────────────────────────────────────────────

        private System.Windows.Forms.Button MakeButton(
            string text,
            System.Drawing.Color back,
            System.Drawing.Color fore,
            int x,
            System.Drawing.Color? borderColor = null)
        {
            var btn = new System.Windows.Forms.Button
            {
                Text = text,
                Location = new System.Drawing.Point(x, 0),
                Size = new System.Drawing.Size(100, 38),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular),
                Cursor = System.Windows.Forms.Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = borderColor ?? back;
            return btn;
        }

        private void StyleGrid(
            System.Windows.Forms.DataGridView dgv,
            System.Drawing.Color accent,
            System.Drawing.Color accentLt,
            System.Drawing.Color bg,
            System.Drawing.Color textMuted,
            System.Drawing.Color border)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                BackColor = bg,
                ForeColor = textMuted,
                Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold),
                Padding = new System.Windows.Forms.Padding(8, 4, 8, 4)
            };
            dgv.DefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                SelectionBackColor = accentLt,
                SelectionForeColor = System.Drawing.ColorTranslator.FromHtml("#1A1916"),
                Padding = new System.Windows.Forms.Padding(8, 4, 8, 4)
            };
            dgv.AlternatingRowsDefaultCellStyle = new System.Windows.Forms.DataGridViewCellStyle
            {
                BackColor = System.Drawing.ColorTranslator.FromHtml("#FAF9F6")
            };
        }

        private void AddRoundBorder(System.Windows.Forms.Control ctrl, System.Drawing.Color color)
        {
            ctrl.Paint += (s, e) =>
            {
                using var pen = new System.Drawing.Pen(color, 1.5f);
                var rect = new System.Drawing.Rectangle(0, 0, ctrl.Width - 1, ctrl.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            };
        }
    }
}