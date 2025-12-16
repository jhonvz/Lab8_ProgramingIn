using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8_1137521
{
    class Program
    {
        static int[] rotleft(int[] vector, int rotaciones)
        {
            int temporal=0;
            for(int recorridorotaciones = 0; recorridorotaciones< rotaciones; recorridorotaciones++)
            {
                for(int recorridovector = 0; recorridovector < vector.Length; recorridovector++)
                {
                    if(recorridovector == 0)
                    {
                        temporal = vector[recorridovector];
                    }
                    if (recorridovector + 1 < vector.Length)
                    {
                        vector[recorridovector] = vector[recorridovector + 1]; 
                    }
                    else if(recorridovector+1 == vector.Length)
                    {
                        vector[recorridovector] = temporal;
                    }
                }
            }
            return vector;
        }
        static void Main(string[] args)
        {
            #region
            int [] vector1 = new int[10];
            int pequeño ,grande, sumatoria = 0, sumatoriapar = 0, sumatoriaimpar=0;
            Random random = new Random();
            Console.WriteLine("laboratorio no. 8");
            for (int recorrido = 0; recorrido < vector1.Length; recorrido ++)
            {
                vector1[recorrido] = random.Next(0, 100) ;
                Console.WriteLine("posicion " + recorrido + " tiene asignado: " + vector1[recorrido]);
            }
            Console.WriteLine();
            pequeño = vector1[0];
            grande = vector1[0];
            for (int recorrido = 1; recorrido < vector1.Length; recorrido++)
            {
                if (vector1[recorrido] < pequeño)
                {
                    pequeño = vector1[recorrido];
                }
                if (vector1[recorrido] > grande)
                {
                    grande = vector1[recorrido];
                }
                sumatoria += vector1[recorrido];
            }
            for (int recorrido = vector1.Length - 1; recorrido >= 0; recorrido--)
            {

                Console.WriteLine("posicion " + recorrido + " tiene asignado: " + vector1[recorrido]);
                if (recorrido % 2 == 0)
                {
                    sumatoriapar += vector1[recorrido];
                }
                else
                {
                    sumatoriaimpar += vector1[recorrido];
                }
            }
            Console.WriteLine("el numero mas pequeño es: " + pequeño);
            Console.WriteLine("el numero mas grande es: " + grande);
            Console.WriteLine("la sumatoria total es: " + sumatoria);
            Console.WriteLine("el promedio es de: "+ ((double)sumatoria/(double)vector1.Length));
            Console.WriteLine("la sumatoria de las pocisiones impares es de : " + sumatoriaimpar);
            Console.WriteLine("la sumatoria de las pocisiones pares es de : " + sumatoriapar);
            #endregion
            int tamaño = 0;

            int cantidadrotaciones = 0;
        ejercicio2_1:
            Console.WriteLine("ingrese el tamaño dle vector");
            try
            {
                tamaño = Convert.ToInt32(Console.ReadLine());

            }
            catch
            {
                Console.WriteLine("el dato ingresado no es numerico");
                goto ejercicio2_1;
            }
        ejercicio2_2:
            Console.WriteLine("ingrese la cantidad de rotaciones");
            try
            {
                cantidadrotaciones = Convert.ToInt32(Console.ReadLine());

            }
            catch
            {
                Console.WriteLine("el dato ingresado no es numerico");
                goto ejercicio2_1;
            }
            int[] creacion = new int[tamaño];
            for(int recorrido = 0; recorrido< creacion.Length; recorrido++)
            {
                creacion[recorrido] = recorrido + 1;
            }
            int[] resultado = rotleft(creacion, cantidadrotaciones);
            Console.WriteLine("[");

            for (int recorrido = 0; recorrido < creacion.Length; recorrido++)
            {
                Console.Write(resultado[recorrido] + " ");
            }
            Console.WriteLine("]");
            Console.ReadKey();

        }
    }
}
