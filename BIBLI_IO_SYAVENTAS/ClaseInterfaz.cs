using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIBLI_IO_SYAVENTAS
{
    public class ClaseInterfaz
    {
        //Metodo para poder dibujar toda la interfaz del programa

        public static void Interfaz()
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("                                                 ");
            Console.WriteLine("           SISTEMAS DE VENTAS - FINAL            ");
            Console.WriteLine("                                                 ");
            Console.ResetColor();


            //Creando la barra que separa el encabezado con la barra de menu y la interfaz
            Console.SetCursorPosition(0, 4);
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("                                                 ");
            Console.ResetColor();

            //Creamos la barra izquierda de la interfaz del programa
            for (int i = 0; i < 25; i++)
            {
                Console.SetCursorPosition(0, 4+i);
                Console.BackgroundColor = ConsoleColor.Green;            
                Console.WriteLine("  ");
                Console.ResetColor();

                Console.SetCursorPosition(49, 4 + i);
                Console.BackgroundColor = ConsoleColor.Green;
                Console.WriteLine("  ");
                Console.ResetColor();
            }
            Console.SetCursorPosition(0,29);
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine("  ");
            Console.ResetColor();

        }

        //Metodo para colocar el menu de manera dinamica

        public static void MenuDinamico()
        {
            //Arreglo que contiene las opciones del menu
            string[] menuDina = { "REGISTAR", "VENTAS", "REPORTES","MODIFICAR","SALIR" };

            //variable que me permite alinear a al izquierda los menus
            int left = 0;

            //variable que nos permita ejecutar el index del arreglo seleccionado
            int indice = 0;

            //variable el tipo tecla que nos permite capturar la tecla que presionamos
            ConsoleKey tecla;

            do
            {
                left = 0;
                //Borramos pantalla
                Console.Clear();
                Interfaz();
                //Listamos el arreglo de manera horizontal
                for (int i = 0; i < menuDina.Length; i++)
                {
                    if (indice == i)
                    {
                        Console.SetCursorPosition(left, 2);
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("  " + menuDina[i]);
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.SetCursorPosition(left, 2);
                        Console.WriteLine("  " + menuDina[i]);
                    }

                    left = left + 16;
                }
                //Permite capturar el tipo de tecla que se presiona
                ConsoleKeyInfo info = Console.ReadKey(true);
                //El valor de la tecla presionada la pasamos a la variable tecla
                tecla = info.Key;

                //Est.Condiconal
                if (tecla == ConsoleKey.RightArrow)
                {
                    indice++;
                    if (indice > menuDina.Length - 1)
                    {
                        indice = 0;
                    }

                } else if (tecla == ConsoleKey.LeftArrow)
                {

                }
            } while (tecla!=ConsoleKey.Enter);
            

        }
    }
}
