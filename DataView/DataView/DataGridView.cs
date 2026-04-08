using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataView
{
    public partial class DataGridView : Form
    {
        public DataGridView()
        {
            InitializeComponent();
        }

        private void DataGridView_Load(object sender, EventArgs e)
        {
            dvgproductos.Columns.Add("codigo", "Codigo");
            dvgproductos.Columns.Add("producto", "Producto");
            dvgproductos.Columns.Add("precio", "Precio");
            dvgproductos.Columns.Add("cantidad", "Cantidad");
            dvgproductos.Columns.Add("total", "Total");


        }



        private void btneliminar_Click(object sender, EventArgs e)
        {
            if(dvgproductos.SelectedRows.Count > 0)
            {
                dvgproductos.Rows.RemoveAt(dvgproductos.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar");
            }

        }

        private void btnagregar_Click(object sender, EventArgs e)
        {

        }

        private void btnagregar_Click_1(object sender, EventArgs e)
        {
            if (txtcodigo.Text == "" || txtproducto.Text == "" || txtprecio.Text == "" || txtcantidad.Text == "")
            {
                MessageBox.Show("No se permiten campos vacios");
            }
            else
            {
                double precio = Convert.ToInt32(txtprecio.Text);
                int cantidad = Convert.ToInt32(txtcantidad.Text);  
                double total = precio * cantidad;

                dvgproductos.Rows.Add (
                    txtcodigo.Text,
                    txtproducto.Text,
                    precio,cantidad,total);
            }
            return;




        }

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtcantidad.Clear();
            txtcodigo.Clear();
            txtprecio.Clear();
            txtproducto.Clear();
            txtcodigo.Focus();
        }

        private void btsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
