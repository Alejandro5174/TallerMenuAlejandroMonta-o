using System;

namespace MatrizdeDatos_AlejandroMontaño;

class Program
{
    static void Main()
    {  
        // vectores
        string[] Cedulas = new string [10];
        string[] Nombres = new string [10];
        string[] Apellidos = new string[10];
        string[] Edades = new string [10];

        string[,] requisitos = new string [10,4];

        Console.WriteLine("Ingrese los datos de los 10  usuarios: ");

        // Con este for llenamos los vectores

        for(int i = 0; i< 10; i++)
        {
            Console.WriteLine($"usuario { i + 1 }");

            Console.Write("Cedula:");
            Cedulas[i] = Console.ReadLine();

            Console.Write("Nombre:");
            Nombres[i] = Console.ReadLine();

            Console.Write("Apellido:");
            Apellidos[i] = Console.ReadLine();

            Console.Write("Edad:");
            Edades[i] = Console.ReadLine();

            requisitos[i,0]=Cedulas[i];
            requisitos[i,1]=Nombres[i];
            requisitos[i,2]=Apellidos[i];
            requisitos[i,3]=Edades[i];
        }
        // enseña los datos en forma de tabla
        
        Console.WriteLine("\tDatos de los usuarios");
        Console.WriteLine("==================================================");
        Console.WriteLine($"{"Cedula",-15}{"Nombre",-15}{"Apellido",-15}{"Edad",-10}");
        Console.WriteLine("==================================================");

        for( int i = 0; i< 10; i++)
        {
                     
         Console.WriteLine($"{requisitos[i,0],-15}{requisitos[i,1],-15}{requisitos[i,2],-15}{requisitos[i,3],-10}");   
           
        }
        Console.WriteLine();
    }     
}
