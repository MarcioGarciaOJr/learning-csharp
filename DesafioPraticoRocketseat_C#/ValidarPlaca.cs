namespace DesafioPraticoRocketseat_C_;

public class ValidarPlaca
{
    public static void Run()
    {
        Console.Write("Digite a placa a ser verificada: ");
        string placa = Console.ReadLine();

        if (placa is null || placa.Length != 7)
        {
            Print(verificarPlaca: false);
            return;
        }

        for (int i = 1; i <= placa.Length; i++)
        {
            if (i >= 1 && i <= 3)
            {
                if (!char.IsLetter(placa[i - 1]))
                {
                    Print(verificarPlaca: false);
                    return;
                }
            }
            else
            {
                if (!char.IsDigit(placa[i - 1]))
                {
                    Print(verificarPlaca: false);
                    return;
                }
            }
        }
        
        Print(verificarPlaca: true);
    }

    private static void Print(bool verificarPlaca)
    {
        if (!verificarPlaca)
            Console.WriteLine("Placa inválida!");   
        else
            Console.WriteLine("Placa válida!");
    }
}
