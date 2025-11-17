
/*
 Modelo de como se debe trabajar su proyecto final

SISTEMAS DE VENTAS
===================
*BIBLIOTECAS
*CLASES
*ARREGLO UNIDIMENSIONALES Y BIDIMENSIONALES
*ESTRUCTURAS REPETITIVAS
*ESTRUCTURAS CONDICONALES 
*OPERADORES ARITMETICOS, LOGICOS Y RELACIONALES
namespace SYS_VENTAS
*/
using System;
using BIBLI_IO_SYAVENTAS;

namespace SYS_VENTAS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClaseInterfaz.Interfaz();
            ClaseInterfaz.MenuDinamico();
            Console.ReadKey();
        }
    }
}
