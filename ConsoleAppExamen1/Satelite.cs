using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppExamen1
{
    internal class Satelite
    {
        private string nombre;
        private double velocidad;
        private bool activo;

        public Satelite(string nombre, double velocidad, bool activo)
        {
            this.nombre = nombre;
            this.velocidad = velocidad;
            this.activo = activo;
        }

        public string GetNombre()
        {  
            return nombre; 
        }

        public double GetVelocidad()
        {
            return velocidad;
        }

        public void Activar()
        {
            this.activo = true;
        }

        public void Desactivar()
        {
            this.activo = false;
        }

        public void AumentarVelocidad(double incremento)
        {
            // Forma 1
            /*
            this.velocidad = this.velocidad + incremento;
            if(this.velocidad < 0)
            {
                this.velocidad = 0;
            }
            */
            // Forma 2
            this.velocidad = Math.Max(0, this.velocidad + incremento);
        }
    }
}
