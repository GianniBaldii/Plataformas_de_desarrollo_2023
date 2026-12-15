using EjemploABM.Controladores;
using EjemploABM.Servicios;
using Guna.UI2.WinForms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace EjemploABM.ControlesDeUsuario
{
    public class HistorialPreciosForm : Form
    {
        private readonly DataGridView grilla = new DataGridView();
        private readonly Guna2TextBox txtBuscar = new Guna2TextBox();
        private readonly DateTimePicker desde = new DateTimePicker();
        private readonly DateTimePicker hasta = new DateTimePicker();
        private readonly Label lblEstado = new Label();
        private readonly int? productoId;
        private Panel encabezado;
        private Panel filtros;

        public HistorialPreciosForm(int? productoId = null)
        {
            this.productoId = productoId;
            Text = productoId.HasValue ? "Historial de precios y costos del producto" : "Historial de precios y costos";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1180, 660);
            MinimumSize = new Size(900, 520);
            BackColor = Color.FromArgb(246, 247, 250);
            ConstruirInterfaz();
            Resize += (s, e) => AcomodarLayout();
            AcomodarLayout();
            CargarHistorial();
        }

        private void ConstruirInterfaz()
        {
            encabezado = new Panel { Name = "encabezado", BackColor = Color.FromArgb(28, 29, 32) };
            var titulo = new Label { Text = "HISTORIAL DE PRECIOS Y COSTOS", ForeColor = Color.White, Font = new Font("Segoe UI", 15F, FontStyle.Bold), AutoSize = true, Location = new Point(22, 12) };
            var subtitulo = new Label { Text = "Trazabilidad de cambios, margen y usuario responsable", ForeColor = Color.FromArgb(195, 195, 195), AutoSize = true, Location = new Point(24, 42) };
            encabezado.Controls.Add(titulo);
            encabezado.Controls.Add(subtitulo);
            Controls.Add(encabezado);

            filtros = new Panel { Name = "filtros", BackColor = Color.White, Padding = new Padding(18, 14, 18, 8) };
            txtBuscar.PlaceholderText = "Buscar producto...";
            txtBuscar.Width = 250;
            txtBuscar.TextChanged += (s, e) => CargarHistorial();
            filtros.Controls.Add(txtBuscar);
            desde.Format = DateTimePickerFormat.Short;
            desde.Width = 105;
            desde.Value = DateTime.Today.AddMonths(-1);
            desde.Left = 275;
            desde.ValueChanged += (s, e) => CargarHistorial();
            filtros.Controls.Add(desde);
            hasta.Format = DateTimePickerFormat.Short;
            hasta.Width = 105;
            hasta.Left = 395;
            // SQL Server puede estar en una zona horaria distinta a Windows;
            // incluir el día siguiente evita ocultar cambios recién registrados.
            hasta.Value = DateTime.Today.AddDays(1);
            hasta.ValueChanged += (s, e) => CargarHistorial();
            filtros.Controls.Add(hasta);
            var ayuda = new Label { Text = "Período", AutoSize = true, ForeColor = Color.Gray, Location = new Point(515, 20) };
            filtros.Controls.Add(ayuda);
            Controls.Add(filtros);

            grilla.ReadOnly = true;
            grilla.AllowUserToAddRows = false;
            grilla.AllowUserToDeleteRows = false;
            grilla.AutoGenerateColumns = true;
            grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilla.MultiSelect = false;
            EstiloAplicacion.PrepararGrilla(grilla);

            lblEstado.Height = 30;
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            lblEstado.Padding = new Padding(18, 0, 0, 0);
            lblEstado.ForeColor = Color.FromArgb(90, 90, 90);
            lblEstado.BackColor = Color.White;
            Controls.Add(lblEstado);
            // El pie debe reservar su espacio antes de que la grilla ocupe el
            // resto; de lo contrario WinForms puede dejar el DataGridView detrás
            // del área blanca del formulario en ciertas escalas DPI.
            Controls.Add(grilla);
            grilla.BringToFront();
        }

        private void AcomodarLayout()
        {
            encabezado.SetBounds(0, 0, ClientSize.Width, 72);
            filtros.SetBounds(0, 72, ClientSize.Width, 62);
            lblEstado.SetBounds(0, Math.Max(134, ClientSize.Height - 30), ClientSize.Width, 30);
            grilla.SetBounds(0, 134, ClientSize.Width, Math.Max(120, ClientSize.Height - 164));
            grilla.BringToFront();
            lblEstado.BringToFront();
        }

        private void CargarHistorial()
        {
            try
            {
                var tabla = new DataTable();
                string sql = @"
SELECT h.fecha_cambio AS Fecha,
       p.nombre AS Producto,
       h.costo_anterior AS [Costo anterior],
       h.costo_nuevo AS [Costo nuevo],
       h.moneda_costo AS Moneda,
       h.cotizacion_dolar AS [Cotización dólar],
       h.precio_anterior AS [Precio anterior],
       h.precio_nuevo AS [Precio nuevo],
       h.motivo AS Motivo,
       ISNULL(u.nombre + ' ' + u.apellido, 'Sistema') AS Usuario
FROM dbo.producto_historial_precio h
INNER JOIN dbo.producto p ON p.id = h.producto_id
LEFT JOIN dbo.usuario u ON u.id = h.usuario_id
WHERE h.fecha_cambio >= @desde
  AND h.fecha_cambio < DATEADD(day, 1, @hasta)
  AND (@productoId IS NULL OR h.producto_id = @productoId)
  AND (@buscar = '' OR p.nombre LIKE '%' + @buscar + '%')
ORDER BY h.fecha_cambio DESC, h.id DESC;";
                using (var connection = DB_Controller.CrearConexion())
                using (var command = new SqlCommand(sql, connection))
                using (var adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.AddWithValue("@desde", desde.Value.Date);
                    command.Parameters.AddWithValue("@hasta", hasta.Value.Date);
                    command.Parameters.AddWithValue("@productoId", productoId.HasValue ? (object)productoId.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@buscar", (txtBuscar.Text ?? string.Empty).Trim());
                    adapter.Fill(tabla);
                }
                grilla.DataSource = tabla;
                FormatearColumnas();
                if (tabla.Rows.Count == 0)
                {
                    lblEstado.Text = productoId.HasValue
                        ? "No hay cambios registrados para este producto en el período seleccionado."
                        : "No hay cambios de precios o costos en el período seleccionado.";
                    lblEstado.ForeColor = Color.FromArgb(110, 110, 110);
                }
                else
                {
                    lblEstado.Text = tabla.Rows.Count + (tabla.Rows.Count == 1 ? " cambio encontrado" : " cambios encontrados");
                    lblEstado.ForeColor = Color.FromArgb(35, 120, 65);
                }
            }
            catch (Exception ex)
            {
                grilla.DataSource = null;
                lblEstado.Text = "No se pudo cargar el historial.";
                MessageBox.Show("No se pudo cargar el historial de precios y costos.\n" + ValidacionEntrada.LimpiarError(ex.Message), "Historial", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormatearColumnas()
        {
            if (grilla.Columns.Count == 0) return;
            grilla.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            grilla.Columns["Costo anterior"].DefaultCellStyle.Format = "C2";
            grilla.Columns["Costo nuevo"].DefaultCellStyle.Format = "C2";
            grilla.Columns["Precio anterior"].DefaultCellStyle.Format = "C2";
            grilla.Columns["Precio nuevo"].DefaultCellStyle.Format = "C2";
            grilla.Columns["Cotización dólar"].DefaultCellStyle.Format = "C2";
        }
    }
}
