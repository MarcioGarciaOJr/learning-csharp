using System.Globalization;

namespace DesafioPraticoRocketseat_C_;

public class CalculosMatematicos
{
    public static void Run()
    {
        double numero1;
        double numero2;

        Console.WriteLine("Para os cálculos, é nessessário informar dois valores númericos");
        Console.Write("Número 1: ");
        while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, new CultureInfo("pt-BR"), out numero1)) 
        {
            Console.Write("Valor inválido. Digite novamente: ");
        };
        Console.Write("Número 2: ");
        while (!double.TryParse(Console.ReadLine(), NumberStyles.Any, new CultureInfo("pt-BR"), out numero2))
        {
            Console.Write("Valor inválido. Digite novamente: ");
        };

        Console.WriteLine("");        
        Console.WriteLine("A soma entre esses dois números: " + (numero1 + numero2));
        Console.WriteLine("A subtração entre os dois números: " + (numero1 - numero2));
        Console.WriteLine("A multiplicação entre os dois números: " + (numero1 * numero2));
        if (numero2 == 0) 
        {
            Console.WriteLine("Não existe divisão por zero!");
        }
        else 
            Console.WriteLine("A divisão entre os dois números: " + (numero1 / numero2));
        Console.WriteLine("A média entre os dois números: " + ((numero1 + numero2)/2));
        Console.WriteLine("-----------------------------------------");
    }
}
