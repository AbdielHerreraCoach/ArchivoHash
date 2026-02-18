using System.Data;
using System.IO;
using System.Xml.Linq;

namespace ArchivoHash
{
    // ─────────────────────────────────────────────────────────────
    //  Registro que representa un archivo en la tabla hash
    // ─────────────────────────────────────────────────────────────
    public class FileRecord
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string FullPath { get; set; }

        public FileRecord(string name, string description, string fullPath)
        {
            Name = name;
            Description = description;
            FullPath = fullPath;
        }
    }

    public partial class Form1 : Form
    {
        // ─────────────────────────────────────────────────────────
        //  TABLA HASH: clave = nombre del archivo (en minúsculas)
        //              valor = FileRecord con sus datos
        // ─────────────────────────────────────────────────────────
        private readonly Dictionary<string, FileRecord> _hashTable
            = new(StringComparer.OrdinalIgnoreCase);

        public Form1()
        {
            InitializeComponent();
            InitializeGrids();
        }

        // ── Helpers ──────────────────────────────────────────────

        /// <summary>Clave hash normalizada a partir del nombre.</summary>
        private static string HashKey(string name) => name.Trim().ToLowerInvariant();

        /// <summary>Reconstruye el DataGridView desde la tabla hash.</summary>
        private void RefreshGrid()
        {
            var dt = new DataTable();
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("FullPath", typeof(string));

            foreach (var record in _hashTable.Values)
                dt.Rows.Add(record.Name, record.Description, record.FullPath);

            dgvFiles.DataSource = dt;
        }

        /// <summary>Devuelve el FileRecord de la fila seleccionada, o null.</summary>
        private FileRecord? GetSelectedRecord()
        {
            if (dgvFiles.CurrentRow == null) return null;
            string name = dgvFiles.CurrentRow.Cells["Name"].Value as string ?? string.Empty;
            _hashTable.TryGetValue(HashKey(name), out var record);
            return record;
        }

        /// <summary>Valida que el registro exista y su archivo en disco también.</summary>
        private bool ValidateRecord(FileRecord? record, out string path)
        {
            path = string.Empty;
            if (record == null)
            {
                MessageBox.Show("Seleccione un archivo en el grid.");
                return false;
            }
            path = record.FullPath;
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                MessageBox.Show("Ruta inválida o archivo no existe.");
                return false;
            }
            return true;
        }

        private void InitializeGrids()
        {
            RefreshGrid();
            dgvProperties.DataSource = new DataTable();
        }

        // ── Crear archivo ─────────────────────────────────────────
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string desc = txtDescription.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Ingrese un nombre de archivo.");
                return;
            }

            // Verificar colisión en la tabla hash O(1)
            if (_hashTable.ContainsKey(HashKey(name)))
            {
                MessageBox.Show($"Ya existe un registro con el nombre '{name}' en la tabla hash.");
                return;
            }

            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK) return;

            string path = Path.Combine(folderBrowserDialog1.SelectedPath, name);
            try
            {
                File.WriteAllText(path, desc);

                // Inserción O(1) en la tabla hash
                var record = new FileRecord(name, desc, path);
                _hashTable[HashKey(name)] = record;

                RefreshGrid();
                MessageBox.Show($"Archivo creado e indexado en hash:\n{path}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear archivo: " + ex.Message);
            }
        }

        // ── Agregar al grid ───────────────────────────────────────
        private void btnAddToGrid_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string desc = txtDescription.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Ingrese un nombre para agregar al grid.");
                return;
            }

            if (_hashTable.ContainsKey(HashKey(name)))
            {
                MessageBox.Show($"La clave '{name}' ya existe en la tabla hash.");
                return;
            }

            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            // Inserción O(1)
            var record = new FileRecord(name, desc, openFileDialog1.FileName);
            _hashTable[HashKey(name)] = record;

            RefreshGrid();
        }

        // ── Abrir archivo ─────────────────────────────────────────
        private void btnOpen_Click(object sender, EventArgs e)
        {
            // Búsqueda O(1) por clave hash
            var record = GetSelectedRecord();
            if (!ValidateRecord(record, out string path)) return;

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el archivo: " + ex.Message);
            }
        }

        // ── Eliminar archivo ──────────────────────────────────────
        private void btnDelete_Click(object sender, EventArgs e)
        {
            var record = GetSelectedRecord();
            if (!ValidateRecord(record, out string path)) return;

            try
            {
                File.Delete(path);

                // Eliminación O(1) de la tabla hash
                _hashTable.Remove(HashKey(record!.Name));

                RefreshGrid();
                MessageBox.Show("Archivo eliminado y removido del índice hash.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar: " + ex.Message);
            }
        }

        // ── Mover archivo ─────────────────────────────────────────
        private void btnMove_Click(object sender, EventArgs e)
        {
            var record = GetSelectedRecord();
            if (!ValidateRecord(record, out string source)) return;

            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK) return;

            string dest = Path.Combine(folderBrowserDialog1.SelectedPath, Path.GetFileName(source));
            try
            {
                File.Move(source, dest);

                // Actualizar ruta en la tabla hash O(1)
                record!.FullPath = dest;

                RefreshGrid();
                MessageBox.Show("Archivo movido y hash actualizado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mover: " + ex.Message);
            }
        }

        // ── Copiar archivo ────────────────────────────────────────
        private void btnCopy_Click(object sender, EventArgs e)
        {
            var record = GetSelectedRecord();
            if (!ValidateRecord(record, out string source)) return;

            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK) return;

            string dest = Path.Combine(folderBrowserDialog1.SelectedPath, Path.GetFileName(source));
            try
            {
                File.Copy(source, dest);
                MessageBox.Show("Archivo copiado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al copiar: " + ex.Message);
            }
        }

        // ── Renombrar archivo ─────────────────────────────────────
        private void btnRename_Click(object sender, EventArgs e)
        {
            var record = GetSelectedRecord();
            if (!ValidateRecord(record, out string source)) return;

            string newName = Microsoft.VisualBasic.Interaction.InputBox(
                "Nuevo nombre de archivo (sin ruta):", "Renombrar", Path.GetFileName(source));

            if (string.IsNullOrEmpty(newName)) return;

            if (_hashTable.ContainsKey(HashKey(newName)))
            {
                MessageBox.Show($"Ya existe un archivo con el nombre '{newName}' en la tabla hash.");
                return;
            }

            string dest = Path.Combine(Path.GetDirectoryName(source) ?? string.Empty, newName);
            try
            {
                File.Move(source, dest);

                // Re-indexar: eliminar clave vieja e insertar nueva O(1) cada una
                _hashTable.Remove(HashKey(record!.Name));
                record.Name = newName;
                record.FullPath = dest;
                _hashTable[HashKey(newName)] = record;

                RefreshGrid();
                MessageBox.Show("Archivo renombrado y re-indexado en hash.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al renombrar: " + ex.Message);
            }
        }

        // ── Mostrar propiedades ───────────────────────────────────
        private void btnShowProperties_Click(object sender, EventArgs e)
        {
            // Búsqueda O(1) por clave hash
            var record = GetSelectedRecord();
            if (!ValidateRecord(record, out string path)) return;

            var fi = new FileInfo(path);
            var props = new DataTable();
            props.Columns.Add("Propiedad", typeof(string));
            props.Columns.Add("Valor", typeof(string));

            props.Rows.Add("Nombre", fi.Name);
            props.Rows.Add("Ruta", fi.FullName);
            props.Rows.Add("Tamaño (bytes)", fi.Length.ToString());
            props.Rows.Add("Creado", fi.CreationTime.ToString());
            props.Rows.Add("Última modificación", fi.LastWriteTime.ToString());

            // Mostrar también la clave hash usada
            props.Rows.Add("Clave Hash", HashKey(fi.Name));

            dgvProperties.DataSource = props;
        }

        private void dgvFiles_SelectionChanged(object sender, EventArgs e)
        {
            // Puedes llamar btnShowProperties_Click aquí si quieres auto-mostrar propiedades
        }
    }
}