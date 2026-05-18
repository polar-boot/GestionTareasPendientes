using System;
using System.Windows.Forms;

namespace GestionTareasPendientes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Btn_eliminar_tarea(object sender, EventArgs e)
        {
            if (IstTareas.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor selecciona una tarea para eliminar.");
                return;
            }

            IstTareas.Items.RemoveAt(IstTareas.SelectedIndex);
        }

        private void Btn_agregar_tarea(object sender, EventArgs e)
        {
            string nuevaTarea = txtTarea.Text.Trim();
            if (string.IsNullOrEmpty(nuevaTarea))
            {
                MessageBox.Show("Por favor ingresa una tarea.", "Campo vacío");
                return;
            }

            IstTareas.Items.Add(nuevaTarea);
            txtTarea.Clear();
            txtTarea.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
