using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    public class ListaSatelites
    {
        private Satelite[] vecSatelites = new Satelite[10];
        private int numSatelites;

        public int AgregarSatelite(Satelite satelite)
        {
            if (numSatelites < vecSatelites.Length)
            {
                vecSatelites[numSatelites] = satelite;
                numSatelites = numSatelites + 1;
                return 0;
            }
            return -1;
        }

        public Satelite? GetSatelite(int pos)
        {
            if (0 <= pos && pos < vecSatelites.Length)
            {
                return vecSatelites[pos];
            }
            return null;
        }

        public int DesactivarPorNombre(string nombre)
        {
            for (int i = 0; i < vecSatelites.Length; i++)
            {
                if (vecSatelites[i].GetNombre() == nombre)
                {
                    vecSatelites[i].Desactivar();
                    return 0;
                }
            }
            return -1;
        }

        public int AumentarVelocidadLentos(double umbral, double incremento)
        {
            var contador = 0;
            for (int i = 0; i < vecSatelites.Length; i++)
            {
                if (vecSatelites[i].GetVelocidad() < umbral)
                {
                    vecSatelites[i].AumentarVelocidad(incremento);
                    contador = contador + 1;
                }
            }
            return contador;
        }
    }
}