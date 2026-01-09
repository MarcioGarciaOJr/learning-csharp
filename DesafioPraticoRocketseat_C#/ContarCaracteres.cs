namespace DesafioPraticoRocketseat_C_;

public class ContarCaracteres
{
    public static void Run()
    {
        Console.Write("Digite uma palavra ou frase: ");
        string frase = Console.ReadLine();

        string fraseFormatada = frase.Trim().Replace(" ", "");

        Console.WriteLine($"A frase/palavra contém {fraseFormatada.Length} caracteres.");
    }
}
