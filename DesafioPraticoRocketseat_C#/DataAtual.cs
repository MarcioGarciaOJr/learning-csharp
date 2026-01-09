using System.Globalization;

namespace DesafioPraticoRocketseat_C_;

public class DataAtual
{
    public static void Run()
    {
        DateTime data = DateTime.Now;

        Console.WriteLine("Formato completo: " + data.ToString("dddd, dd MMM yyyy HH:mm:ss", new CultureInfo("pt-BR")));
        Console.WriteLine("Apenas data     : " + data.ToString("d", new CultureInfo("pt-BR")));
        Console.WriteLine("Apenas hora     : " + data.ToString("HH:mm:ss", new CultureInfo("pt-BR")));
        Console.WriteLine("Mês por extenso : " + data.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR")));
        Console.WriteLine("-----------------------------------------");
    }
}
