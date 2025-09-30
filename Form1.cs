using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoIntegrador
{
    public partial class Gestor : Form
    {
        private GestorEstudiantes gestor = new GestorEstudiantes();
        public Gestor()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int idBuscado = int.Parse(txtID.Text);
            var encontrado = gestor.BuscarPorId(idBuscado);

            if (encontrado != null)
                MessageBox.Show("Encontrado: " + encontrado.ToString());
            else
                MessageBox.Show("Estudiante no encontrado");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string mensaje = gestor.AgregarEstudiante(
               txtNombre.Text,
               int.Parse(txtEdad.Text),
               double.Parse(txtCalificacion.Text)
           );

            MessageBox.Show(mensaje);
            LimpiarCampos();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            txtEstudiantes.Clear();
            foreach (var est in gestor.ListarEstudiantes())
            {
                txtEstudiantes.AppendText(est.ToString() + Environment.NewLine);
            }
        }

        private void btnPromedio_Click(object sender, EventArgs e)
        {
            double promedio = gestor.CalcularPromedio();
            MessageBox.Show("Promedio general: " + promedio.ToString("0.00"));
        }
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtCalificacion.Clear();
        }
    }
}
