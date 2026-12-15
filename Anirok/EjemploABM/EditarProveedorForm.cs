using System;
using System.Drawing;
using System.Windows.Forms;
using EjemploABM.Modelo;
using EjemploABM.Servicios;

namespace EjemploABM
{
    public class EditarProveedorForm : Form
    {
        private readonly TextBox[] campos = new TextBox[6];
        private readonly string[] etiquetas = { "Nombre", "Contacto", "Teléfono", "Email", "Dirección", "CUIT" };
        public Proveedor Proveedor { get; private set; }

        public EditarProveedorForm(Proveedor proveedor = null)
        {
            Text = proveedor == null ? "Nuevo proveedor" : "Editar proveedor";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog; MinimizeBox = false; MaximizeBox = false; ShowInTaskbar = false; ClientSize = new Size(540, 430); BackColor = EstiloAplicacion.Fondo; Font = new Font("Segoe UI", 9F);
            var encabezado = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = EstiloAplicacion.Oscuro, Padding = new Padding(24, 14, 24, 10) };
            encabezado.Controls.Add(new Label { Text = proveedor == null ? "Nuevo proveedor" : "Editar proveedor", Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 16F) });
            Controls.Add(encabezado);
            for (int i = 0; i < etiquetas.Length; i++)
            {
                Controls.Add(new Label { Text = etiquetas[i] + ":", AutoSize = true, Location = new Point(32, 88 + i * 45), Font = new Font("Segoe UI Semibold", 9F) });
                campos[i] = new TextBox { Location = new Point(145, 84 + i * 45), Size = new Size(355, 28), MaxLength = i == 4 ? 160 : 120, Font = new Font("Segoe UI", 10F), BorderStyle = BorderStyle.FixedSingle };
                Controls.Add(campos[i]);
            }
            if (proveedor != null) { campos[0].Text = proveedor.Nombre; campos[1].Text = proveedor.Contacto; campos[2].Text = proveedor.Telefono; campos[3].Text = proveedor.Email; campos[4].Text = proveedor.Direccion; campos[5].Text = proveedor.Cuit; }
            var guardar = new Button { Text = "Guardar", Location = new Point(310, 370), Size = new Size(95, 34), FlatStyle = FlatStyle.Flat, BackColor = EstiloAplicacion.Rojo, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9F) }; guardar.FlatAppearance.BorderSize = 0; guardar.Click += Guardar_Click; Controls.Add(guardar);
            var cancelar = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(415, 370), Size = new Size(85, 34), FlatStyle = FlatStyle.Flat, BackColor = EstiloAplicacion.Oscuro, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9F) }; cancelar.FlatAppearance.BorderSize = 0; Controls.Add(cancelar);
            AcceptButton = guardar; CancelButton = cancelar;
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(campos[0].Text) || campos[0].Text.Trim().Length > 100) { MessageBox.Show("Ingresá un nombre de proveedor válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning); campos[0].Focus(); return; }
            string telefono = SoloDigitos(campos[2].Text);
            if (!string.IsNullOrWhiteSpace(campos[2].Text) && !ValidacionEntrada.SoloDigitos(telefono, 6, 20)) { MessageBox.Show("Ingresá un teléfono válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning); campos[2].Focus(); return; }
            if (!string.IsNullOrWhiteSpace(campos[3].Text) && !ValidacionEntrada.Email(campos[3].Text)) { MessageBox.Show("Ingresá un email válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning); campos[3].Focus(); return; }
            string cuit = SoloDigitos(campos[5].Text);
            if (!string.IsNullOrWhiteSpace(cuit) && !ValidacionEntrada.SoloDigitos(cuit, 8, 13)) { MessageBox.Show("Ingresá un CUIT válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning); campos[5].Focus(); return; }
            Proveedor = new Proveedor { Nombre = campos[0].Text.Trim(), Contacto = campos[1].Text.Trim(), Telefono = telefono, Email = campos[3].Text.Trim(), Direccion = campos[4].Text.Trim(), Cuit = cuit };
            DialogResult = DialogResult.OK; Close();
        }

        private static string SoloDigitos(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return string.Empty;
            var resultado = new System.Text.StringBuilder();
            foreach (char caracter in valor)
                if (char.IsDigit(caracter)) resultado.Append(caracter);
            return resultado.ToString();
        }
    }
}
