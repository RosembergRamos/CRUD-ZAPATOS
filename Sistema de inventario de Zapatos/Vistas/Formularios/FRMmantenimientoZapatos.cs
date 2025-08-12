using Modelos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.Formularios
{
    public partial class FRMmantenimientoZapatos : Form
    {
        public FRMmantenimientoZapatos()
        {
            InitializeComponent();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void FRMmantenimientoZapatos_Load(object sender, EventArgs e)
        {
            mostrarCategoria();
            mostrarZapatos();
        }

        private void mostrarZapatos()
        {
            dataGridViewProductos.DataSource = null;
            dataGridViewProductos.DataSource = Zapato.cargarZapatos();


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Zapato.cargarZapatos();
        }

        private void mostrarCategoria()
        {
            cbCategoria.DataSource = null;
            cbCategoria.DataSource = Categoria.cargarCategoria();
            cbCategoria.DisplayMember = "Nombre";
            cbCategoria.ValueMember = "id";
            cbCategoria.SelectedIndex = -1;

            cbActualizar.DataSource = null;
            cbActualizar.DataSource = Categoria.cargarCategoria();
            cbActualizar.DisplayMember = "Nombre";
            cbActualizar.ValueMember = "id";
            cbActualizar.SelectedIndex = -1;
        }

        public string imagenseleccionado = "";

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Zapato zap = new Zapato();
                zap.Nombre = txtNombreZapato.Text;
                zap.Precio = double.Parse(txtPrecio.Text);
                zap.FechaCreacion = dateTimePickerFecha.Value;
                zap.IdCategoria = Convert.ToInt32(cbCategoria.SelectedValue);
                zap.ImagenURL = imagenseleccionado;
                zap.insertarZapatos();
                //Debo llamar al metodo mostrar porque quiero ver lo ultimo que registre
                mostrarZapatos();
                MessageBox.Show("Ecelente datos registrados","Datos Correctos",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex, "error de informacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            Zapato zap = new Zapato();
            int id = int.Parse(dataGridViewProductos.CurrentRow.Cells[0].Value.ToString());
            string registroAEliminar = dataGridViewProductos.CurrentRow.Cells[1].Value.ToString();
            DialogResult respuesta = MessageBox.Show("¿Quieres eliminar este registro?\n"+ registroAEliminar,"Eliminando un Registro",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if(respuesta == DialogResult.Yes)
            {
                if (zap.eliminarZapatos(id)==true)
                {
                    MessageBox.Show("Registro eliminado \n" + registroAEliminar, "Eliminando", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    mostrarZapatos();
                }
            }
            else
            {
                MessageBox.Show("Registro no eliminado", "No seleccionado", MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            mostrarZapatos();
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBox1.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            //dateTimePicker1.Value = DateTime.Parse(dataGridView1.CurrentRow.Cells[3].Value.ToString());

            //Precio
            //Fecha
            //Categoria
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Zapato zapatazo = new Zapato();
            zapatazo.Nombre = textBox2.Text;
            zapatazo.Precio = double.Parse(textBox1.Text);
            zapatazo.IdCategoria = Convert.ToInt32(cbActualizar.SelectedValue);
            zapatazo.ImagenURL = imagenseleccionado;
            zapatazo.FechaCreacion = dateTimePicker1.Value;
            zapatazo.IdZapato = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());

            if (zapatazo.actualizarZapato())
            {
                mostrarZapatos();
            }
            else
            {
                MessageBox.Show("Error al actualizar la informacion", "Actualizar fallooo");
            }

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = Zapato.Buscar(txtBuscar.Text);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
