using EjemploABM.Controladores;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EjemploABM.ControlesDeUsuario
{
    public class ConsultasContactoForm : Form
    {
        private readonly DataGridView grilla = new DataGridView();
        private readonly TextBox buscar = new TextBox();
        private readonly Label resumen = new Label();

        public ConsultasContactoForm()
        {
            Text = "Consultas recibidas desde la Web";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1120, 650);
            MinimumSize = new Size(850, 500);
            BackColor = Color.FromArgb(246, 247, 250);
            var encabezado = CrearEncabezado("Consultas web", "Mensajes enviados desde el formulario de contacto");
            var herramientas = new Panel { Dock = DockStyle.Top, Height = 74, Padding = new Padding(24, 16, 24, 12), BackColor = Color.White };
            buscar.Dock = DockStyle.Left; buscar.Width = 420; buscar.Font = new Font("Segoe UI", 10F); buscar.BorderStyle = BorderStyle.FixedSingle; buscar.TextChanged += (s, e) => Cargar();
            resumen.Dock = DockStyle.Right; resumen.AutoSize = true; resumen.TextAlign = ContentAlignment.MiddleRight; resumen.Font = new Font("Segoe UI", 9F); resumen.ForeColor = Color.FromArgb(100, 108, 120);
            herramientas.Controls.Add(resumen); herramientas.Controls.Add(buscar); ConfigurarGrilla();
            Controls.Add(grilla); Controls.Add(herramientas); Controls.Add(encabezado); Shown += (s, e) => Cargar();
        }

        private static Panel CrearEncabezado(string titulo, string subtitulo)
        {
            var panel = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(24, 18, 24, 12), BackColor = Color.FromArgb(25, 25, 25) };
            panel.Controls.Add(new Label { Text = subtitulo, Dock = DockStyle.Bottom, Height = 24, ForeColor = Color.FromArgb(190, 196, 205), Font = new Font("Segoe UI", 9F) });
            panel.Controls.Add(new Label { Text = titulo, Dock = DockStyle.Top, Height = 38, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 20F) });
            return panel;
        }

        private void ConfigurarGrilla()
        {
            grilla.Dock = DockStyle.Fill; grilla.ReadOnly = true; grilla.AllowUserToAddRows = false; grilla.AllowUserToResizeRows = false; grilla.AutoGenerateColumns = true; grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grilla.MultiSelect = false; grilla.BackgroundColor = Color.White; grilla.BorderStyle = BorderStyle.None; grilla.GridColor = Color.FromArgb(232, 235, 240); grilla.RowTemplate.Height = 38; grilla.ColumnHeadersHeight = 42; grilla.EnableHeadersVisualStyles = false;
            grilla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(25, 25, 25), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9F), Alignment = DataGridViewContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 8, 0) };
            grilla.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(40, 45, 52), SelectionBackColor = Color.FromArgb(255, 235, 235), SelectionForeColor = Color.FromArgb(40, 45, 52), Padding = new Padding(8, 0, 8, 0) };
            grilla.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(250, 251, 253) };
        }

        private void Cargar()
        {
            try
            {
                var texto = (buscar.Text ?? "").Trim();
                var datos = Contacto_Controller.ObtenerTodos().Where(c => string.IsNullOrWhiteSpace(texto) || (c.Asunto + " " + c.Email + " " + c.Estado).IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                grilla.DataSource = datos; resumen.Text = datos.Count == 1 ? "1 consulta" : datos.Count + " consultas";
                if (grilla.Columns.Contains("Mensaje")) grilla.Columns["Mensaje"].FillWeight = 220;
                if (grilla.Columns.Contains("Id")) grilla.Columns["Id"].HeaderText = "N°";
                if (grilla.Columns.Contains("Fecha")) grilla.Columns["Fecha"].HeaderText = "Recibida";
            }
            catch (Exception ex) { MessageBox.Show("No se pudieron cargar las consultas.\n" + ex.Message, "Consultas web", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
