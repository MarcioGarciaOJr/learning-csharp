namespace DesafioPraticoRocketseat_C_;

public class ConcatenarNomeSobrenome
{
    public static void Run(string nome)
    {
        bool validarSobrenome = true;
        string sobrenome;
        do
        {
            Console.Write("Diga qual é seu sobrenome: ");
            sobrenome = Console.ReadLine();

            if (sobrenome is null || sobrenome.Length == 0)
            {
                Console.WriteLine("Você deve inserir um sobrenome para prosseguir!");
                validarSobrenome = false;
            }
            else
                validarSobrenome = true;
        }
        while (!validarSobrenome);

        Console.WriteLine($"{nome} {sobrenome}");
    }
}
