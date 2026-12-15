using EjemploABM.Controladores;
using EjemploABM.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EjemploABM.Servicios;

namespace EjemploABM
{
    public partial class FormEliminarProd : Form
    {
        int id_eliminar;
        string imagenEliminar;
        bool desactivar;





        private Producto prod;
        public FormEliminarProd()
        {
            InitializeComponent();
        }


        public FormEliminarProd(Producto prod_eliminar)
        {
            InitializeComponent();
            id_eliminar = prod_eliminar.Id;
            imagenEliminar = prod_eliminar.Img;
            desactivar = prod_eliminar.EstaActivo;
            txt_id_prod.Text = id_eliminar.ToString();
            pictureBoxEliminar.Image = ImagenProductoService.Cargar(imagenEliminar);
            label1.Text = desactivar
                ? "¿Desea desactivar el producto seleccionado?"
                : "¿Desea activar el producto seleccionado?";
            btn_sieliminar.Text = desactivar ? "Desactivar" : "Activar";
        }

        private void btn_sieliminar_Click(object sender, EventArgs e)
        {
            ConfirmarEliminacion();
        }

        private void btn_noeliminar_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnCerrarVentana_Click(object sender, EventArgs e)
        {
            this.Hide();
        }



        private void ConfirmarEliminacion()
        {
            if (Producto_Controller.CambiarEstadoProducto(id_eliminar, !desactivar))
            {
                MessageBox.Show(desactivar ? "El producto fue dado de baja y ya no estará disponible para nuevas ventas." : "El producto fue reactivado y volverá a estar disponible para la venta.", "Producto actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

    }
}
