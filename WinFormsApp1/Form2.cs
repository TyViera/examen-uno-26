using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        private Satelite satelite;

        public Form2()
        {
            InitializeComponent();
        }

        public void SetSatelite(Satelite satelite)
        {
            this.satelite = satelite;
            // label cambia de texto
            ActualizarLabels();
        }

        private void ActualizarLabels()
        {
            nombreLbl.Text = "Nombre: " + satelite.GetNombre();
            velocidadLbl.Text = "Velocidad: " + satelite.GetVelocidad();
        }

        public void CambiarLabels()
        {
            // label cambia de texto

        }

        private void acelerarBtn_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            //label cambie de texto

        }

        private void pararBtn_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            satelite.AumentarVelocidad(5);
            ActualizarLabels();
        }
    }
}
