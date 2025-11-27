using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyectoCoppel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

            private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = Nombre.Text;
            string fecha = Fecha.Text;
            string direccion = Direccion.Text;
            string estado = listEstados.SelectedItem?.ToString() ?? "Sin seleccionar";
            string horario = rdbMatutino.Checked ? "Matutino" :
                             rdbVespertino.Checked ? "Vespertino" : "Sin seleccionar";

            MessageBox.Show(
                $"Nombre: {nombre}\nFecha: {fecha}\nDirección: {direccion}\nEstado: {estado}\nHorario: {horario}",
                "Expediente guardado"
            );
        }

        private void textnNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

