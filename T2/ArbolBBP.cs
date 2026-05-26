using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2
{
    internal class ArbolBBP

    {
        private NodoP Primero { get; set; }

        public ArbolBBP()
        {
            Primero = null;
        }


        public void Agrega(Empleado e)
        {
            Primero = RecorridoRecursivoInsertar(Primero, e);
        }

        private NodoP RecorridoRecursivoInsertar(NodoP n, Empleado e)
        {
            if (n == null)
                return new NodoP(e);

            if (e.Codigo < n.Valor.Codigo)
                n.Izqu = RecorridoRecursivoInsertar(n.Izqu, e);
            else if (e.Codigo > n.Valor.Codigo)
                n.Dere = RecorridoRecursivoInsertar(n.Dere, e);

            return n;
        }

        public void MuestraInCodigo()
        {
            RecorridoRecursivoInorden(Primero);
            Console.WriteLine();
        }

        private void RecorridoRecursivoInorden(NodoP n)
        {
            if (n != null)
            {
                RecorridoRecursivoInorden(n.Izqu);
                Console.WriteLine(n.Valor);
                RecorridoRecursivoInorden(n.Dere);
            }
        }


        public void MuestraPosAntiguedad()
        {
            RecorridoRecursivoPostorden(Primero);
        }

        private void RecorridoRecursivoPostorden(NodoP n)
        {
            if (n != null)
            {
                RecorridoRecursivoPostorden(n.Izqu);
                RecorridoRecursivoPostorden(n.Dere);
                Console.WriteLine(n.Valor);
            }
        }


        public int MayoresA(int antiguedad)
        {
            return RecorridoRecursivoContarMayores(Primero, antiguedad);
        }

        private int RecorridoRecursivoContarMayores(NodoP n, int antiguedad)
        {
            if (n == null)
                return 0;

            int cont = 0;

            if (n.Valor.Antiguedad > antiguedad)
                cont = 1;

            return cont + RecorridoRecursivoContarMayores(n.Izqu, antiguedad) +
                   RecorridoRecursivoContarMayores(n.Dere, antiguedad);
        }


        public string Penultimo()
        {
            List<Empleado> lista = new List<Empleado>();
            ObtenerLista(Primero, lista);

            if (lista.Count >= 2)
                return lista[lista.Count - 2].ToString();
            else if (lista.Count == 1)
                return lista[0].ToString();

            return "No hay empleados";
        }

        private void ObtenerLista(NodoP n, List<Empleado> lista)
        {
            if (n != null)
            {
                ObtenerLista(n.Izqu, lista);
                lista.Add(n.Valor);
                ObtenerLista(n.Dere, lista);
            }
        }
    }
}