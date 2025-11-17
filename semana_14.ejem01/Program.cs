using System;

namespace semana_14.ejem01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //creamos arreglo bidimensional
            string[,] arregloBidimensional = new string [3,2];

            string[,] arregloCurso = { { "FUNAL", "FUNDAMENTOS DE ALGORITMOS", "5", "6" }, { "MATBA", "MATEMATICA BASICA", "3", "4" }, { "COMUN", "COMUNICACION 1", "3", "5" } };

            string[,] arregloProducto = new string[100, 5];

            //Mostrando los datos de un arreglo arregloCurso

            Console.WriteLine(arregloCurso[0, 0]);
            Console.WriteLine(arregloCurso[0, 1]);
            Console.WriteLine(arregloCurso[0, 2]);
            Console.WriteLine(arregloCurso[0, 3]);

            //Mostrar los datos usando estructuras repetitivas

            Console.WriteLine("Tamaño de la filas: " + arregloCurso.GetLength(0));//Tamaño de filas
            Console.WriteLine("Tamaño de la columnas: " + arregloCurso.GetLength(1));//Tamaño de columnas 

            //Este for nos permite leer la filas del arreglo con las funcion GETLENGTH(0)
            for (int i = 0; i < arregloCurso.GetLength(0); i++)
            {
                //Este segundo for me permite leer las columnas del arreglo con la funcion GETLENGTH(1)
                for (int j = 0; j < arregloCurso.GetLength(0); j++)
                {
                    Console.Write(" | " + arregloCurso[i, j] + " | ");

                }
                //Al terminar de leer todas las columnas, se hace un salto de linea
                Console.WriteLine();

            }

            

        }
    }
}
