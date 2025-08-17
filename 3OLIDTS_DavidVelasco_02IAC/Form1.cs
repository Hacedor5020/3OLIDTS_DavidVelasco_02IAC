using System;
using System.Drawing;
using System.Windows.Forms;

namespace _3OLIDTS_DavidVelasco_02c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Configuración inicial del formulario
            this.Text = "Saludo Personal";
            this.BackColor = Color.FromArgb(230, 255, 255); // Fondo cian muy claro
        }

        private void tbNombre_TextChanged(object sender, EventArgs e)
        {
            // Limpiar mensaje anterior cuando el usuario escribe
            if (!string.IsNullOrEmpty(lblSaludo.Text))
            {
                lblSaludo.Text = "";
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string nombre = tbNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                lblSaludo.Text = "Por favor, ingresa tu nombre";
                lblSaludo.ForeColor = Color.FromArgb(0, 180, 180); // Cian oscuro para error
            }
            else
            {
                lblSaludo.Text = "¡Hola " + nombre + "! :)";
                lblSaludo.ForeColor = Color.FromArgb(0, 120, 120); // Cian más oscuro para éxito
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Limpiar el campo de texto y el mensaje
            tbNombre.Clear();
            lblSaludo.Text = "";
            tbNombre.Focus(); // Poner el foco en el campo de texto
        }
    }
}