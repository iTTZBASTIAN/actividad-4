using System;

class Program
{
        static void checkNumber(int numero)
    {
        if (numero > 0 )
        {
            return "el numero es positivo";
        }
        else if (numero < 0)
            {
                return "el numero es negativo";
            }
                else
            {
             return "el numero es 0";
            }   
        }
    static void Main()
    {
        Console.WriteLine("evaluador de numeros");

        Console.Write("Por favor, ingresa un número entero: ");
        string entrada = Console.ReadLine();

        int numero = int.Parse(entrada);

        string mensajeFinal = CheckNumber(numero);

        Console.WriteLine($"\nResultado: {mensajeFinal}");
        Console.WriteLine("----------------------------");

    }
}