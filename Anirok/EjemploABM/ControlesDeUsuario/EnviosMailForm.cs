using EjemploABM.Controladores;
using EjemploABM.Servicios;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace EjemploABM.ControlesDeUsuario
{
    public class EnviosMailForm : Form
    {
        private readonly DataGridView grilla = new DataGridView();
        private readonly Button reintentar;
        private readonly Label resumen = new Label();
        private readonly Label seleccion = new Label();

        public EnviosMailForm()
        {
            Text = "Historial de envíos de mail"; StartPosition = FormStartPosition.CenterParent; Size = new Size(1120, 650); MinimumSize = new Size(850, 500); BackColor = Color.FromArgb(246, 247, 250);
            var encabezado = CrearEncabezado();
            var barra = new Panel { Dock = DockStyle.Bottom, Height = 70, Padding = new Padding(24, 14, 24, 14), BackColor = Color.White };
            reintentar = new Button { Text = "↻  Reintentar seleccionado", Dock = DockStyle.Left, Width = 210, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(210, 0, 0), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9F), Cursor = Cursors.Hand };
            reintentar.FlatAppearance.BorderSize = 0; reintentar.Click += ReintentarClick; reintentar.Enabled = false;
            seleccion.Dock = DockStyle.Left; seleccion.AutoSize = true; seleccion.Margin = new Padding(16, 9, 0, 0); seleccion.Padding = new Padding(16, 8, 16, 0); seleccion.Text = "Hacé clic en una fila para seleccionarla"; seleccion.Font = new Font("Segoe UI", 9F); seleccion.ForeColor = Color.FromArgb(100, 108, 120);
            resumen.Dock = DockStyle.Right; resumen.AutoSize = true; resumen.TextAlign = ContentAlignment.MiddleRight; resumen.Font = new Font("Segoe UI", 9F); resumen.ForeColor = Color.FromArgb(100, 108, 120);
            barra.Controls.Add(resumen); barra.Controls.Add(seleccion); barra.Controls.Add(reintentar); ConfigurarGrilla();
            Controls.Add(grilla); Controls.Add(barra); Controls.Add(encabezado); Shown += (s, e) => Cargar();
        }

        private static Panel CrearEncabezado()
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(24, 18, 24, 12), BackColor = Color.FromArgb(25, 25, 25) };
            panel.Controls.Add(new Label { Text = "Seguimiento de envíos", Dock = DockStyle.Bottom, Height = 24, ForeColor = Color.FromArgb(190, 196, 205), Font = new Font("Segoe UI", 9F) });
            panel.Controls.Add(new Label { Text = "Envíos de mail", Dock = DockStyle.Top, Height = 38, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 20F) });
            return panel;
        }

        private void ConfigurarGrilla()
        {
            grilla.Dock = DockStyle.Fill; grilla.ReadOnly = true; grilla.AllowUserToAddRows = false; grilla.AllowUserToResizeRows = false; grilla.AutoGenerateColumns = true; grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grilla.MultiSelect = false; grilla.BackgroundColor = Color.White; grilla.BorderStyle = BorderStyle.None; grilla.GridColor = Color.FromArgb(232, 235, 240); grilla.RowTemplate.Height = 38; grilla.ColumnHeadersHeight = 42; grilla.EnableHeadersVisualStyles = false;
            grilla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(25, 25, 25), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9F), Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 8, 0) };
            grilla.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(40, 45, 52), SelectionBackColor = Color.FromArgb(210, 0, 0), SelectionForeColor = Color.White, Padding = new Padding(8, 0, 8, 0) };
            grilla.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(250, 251, 253) };
            grilla.SelectionChanged += (s, e) => ActualizarSeleccion();
            grilla.CellClick += (s, e) => { if (e.RowIndex >= 0) { grilla.ClearSelection(); grilla.Rows[e.RowIndex].Selected = true; ActualizarSeleccion(); } };
            grilla.CellFormatting += (s, e) => { if (e.RowIndex < 0 || !grilla.Columns.Contains("Estado")) return; var estado = Convert.ToString(grilla.Rows[e.RowIndex].Cells["Estado"].Value); if (string.Equals(estado, "Enviado", StringComparison.OrdinalIgnoreCase)) e.CellStyle.ForeColor = Color.FromArgb(24, 135, 84); else if (string.Equals(estado, "Error", StringComparison.OrdinalIgnoreCase)) e.CellStyle.ForeColor = Color.FromArgb(190, 35, 35); else if (string.Equals(estado, "Pendiente", StringComparison.OrdinalIgnoreCase)) e.CellStyle.ForeColor = Color.FromArgb(180, 120, 0); };
        }

        private void ActualizarSeleccion()
        {
            var fila = grilla.SelectedRows.Count > 0 ? grilla.SelectedRows[0] : grilla.CurrentRow;
            int id;
            if (fila != null && grilla.Columns.Contains("Id") && int.TryParse(Convert.ToString(fila.Cells["Id"].Value), out id))
            {
                reintentar.Enabled = true;
                seleccion.Text = "Envío seleccionado: #" + id;
                seleccion.ForeColor = Color.FromArgb(45, 55, 65);
            }
            else
            {
                reintentar.Enabled = false;
                seleccion.Text = "Hacé clic en una fila para seleccionarla";
                seleccion.ForeColor = Color.FromArgb(100, 108, 120);
            }
        }

        private void Cargar()
        {
            try { grilla.DataSource = null; var datos = EmailEnvio_Controller.ObtenerTodos(); grilla.DataSource = datos; grilla.ClearSelection(); ActualizarSeleccion(); resumen.Text = datos.Count == 1 ? "1 envío registrado" : datos.Count + " envíos registrados"; if (grilla.Columns.Contains("Fecha")) grilla.Columns["Fecha"].HeaderText = "Fecha"; if (grilla.Columns.Contains("Error")) grilla.Columns["Error"].FillWeight = 220; }
            catch (Exception ex) { grilla.DataSource = null; MessageBox.Show("No se pudo cargar el historial de envíos.\n" + ValidacionEntrada.LimpiarError(ex.Message), "Envíos de mail", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void ReintentarClick(object sender, EventArgs e)
        {
            var fila = grilla.SelectedRows.Count > 0 ? grilla.SelectedRows[0] : grilla.CurrentRow;
            if (fila == null || !grilla.Columns.Contains("Id") || !int.TryParse(Convert.ToString(fila.Cells["Id"].Value), out int id)) { MessageBox.Show("Seleccioná una fila del historial para reintentar el envío.", "Envíos de mail", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try { EmailService.Reintentar(id); MessageBox.Show("El envío fue realizado.", "Envíos de mail", MessageBoxButtons.OK, MessageBoxIcon.Information); Cargar(); }
            catch (Exception ex) { MessageBox.Show("No se pudo reenviar el mensaje.\n" + ValidacionEntrada.LimpiarError(ex.Message), "Envíos de mail", MessageBoxButtons.OK, MessageBoxIcon.Warning); Cargar(); }
        }
    }
}
