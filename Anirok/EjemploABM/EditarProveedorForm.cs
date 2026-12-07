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
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog; MinimizeBox = false; MaximizeBox = false; ShowInTaskbar = false; ClientSize = new Size(500, 380); Font = new Font("Segoe UI", 9F);
            for (int i = 0; i < etiquetas.Length; i++)
            {
                Controls.Add(new Label { Text = etiquetas[i] + ":", AutoSize = true, Location = new Point(24, 24 + i * 45) });
                campos[i] = new TextBox { Location = new Point(135, 20 + i * 45), Size = new Size(335, 27), MaxLength = i == 4 ? 160 : 120 };
                Controls.Add(campos[i]);
            }
            if (proveedor != null) { campos[0].Text = proveedor.Nombre; campos[1].Text = proveedor.Contacto; campos[2].Text = proveedor.Telefono; campos[3].Text = proveedor.Email; campos[4].Text = proveedor.Direccion; campos[5].Text = proveedor.Cuit; }
            var guardar = new Button { Text = "Guardar", Location = new Point(310, 320), Size = new Size(85, 30) }; guardar.Click += Guardar_Click; Controls.Add(guardar);
            var cancelar = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(405, 320), Size = new Size(85, 30) }; Controls.Add(cancelar);
            AcceptButton = guardar; CancelButton = cancelar;
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(campos[0].Text) || campos[0].Text.Trim().Length > 100) { MessageBox.Show("Ingresá un nombre de proveedor válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning); campos[0].Focus(); return; }
            if (!string.IsNullOrWhiteSpace(campos[2].Text) && !ValidacionEntrada.SoloDigitos(campos[2].Text, 6, 20)) { MessageBox.Show("Ingresá un teléfono válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning); campos[2].Focus(); return; }
            if (!string.IsNullOrWhiteSpace(campos[3].Text) && !ValidacionEntrada.Email(campos[3].Text)) { MessageBox.Show("Ingresá un email válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning); campos[3].Focus(); return; }
            string cuit = campos[5].Text.Replace("-", "").Trim();
            if (!string.IsNullOrWhiteSpace(cuit) && !ValidacionEntrada.SoloDigitos(cuit, 8, 13)) { MessageBox.Show("Ingresá un CUIT válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning); campos[5].Focus(); return; }
            Proveedor = new Proveedor { Nombre = campos[0].Text.Trim(), Contacto = campos[1].Text.Trim(), Telefono = campos[2].Text.Trim(), Email = campos[3].Text.Trim(), Direccion = campos[4].Text.Trim(), Cuit = cuit };
            DialogResult = DialogResult.OK; Close();
        }
    }
}
