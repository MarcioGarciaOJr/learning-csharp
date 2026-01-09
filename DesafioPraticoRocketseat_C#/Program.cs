using DesafioPraticoRocketseat_C_;

namespace Desafio;

class Program()
{
    static void Main()
    {
        bool validarNome = true;
        string nome;
        do
        {
            Console.Write("Para iniciar, digite o seu nome: ");
            nome = Console.ReadLine().Trim();

            if (nome is null || nome == "")
            {
                Console.WriteLine("\nVocê deve digitar um nome!");
                validarNome = false;
            }
            else
                validarNome = true;
        }
        while (!validarNome);


        Console.WriteLine($"\nOlá, {nome}! Seja muito bem-vindo!");

        while (true)
        {

            bool validarOpcao = true;
            string opcao;

            do
            {
                Console.WriteLine("" +
                    "-----------------------------------------" +
                    "\n1- Concatenar NOME e SOBRENOME." +
                    "\n2- Cálculos matemáticos." +
                    "\n3- Contar caracteres." +
                    "\n4- Validar placa de um veículo." +
                    "\n5- Exibir DATA ATUAL em vários formatos." +
                    "\n6- Encerrar.");
                Console.WriteLine("-----------------------------------------");
                Console.Write("Selecione a opção desejada: ");
                opcao = Console.ReadLine();

                if (opcao != "1" && opcao != "2" && opcao != "3" && opcao != "4" && opcao != "5" && opcao != "6")
                {
                    Console.WriteLine("\nOpção inválida!\nTente selecionar novamente!");
                    validarOpcao = false;
                }
                else
                    validarOpcao = true;
            }
            while (!validarOpcao);

            Console.WriteLine("");
            switch (opcao)
            {
                case "1":
                    {
                        ConcatenarNomeSobrenome.Run(nome: nome);
                    }
                    break;
                case "2":
                    {
                        CalculosMatematicos.Run();
                    }
                    break;
                case "3":
                    {
                        ContarCaracteres.Run();
                    }
                    break;
                case "4":
                    {
                        ValidarPlaca.Run();
                    }
                    break;
                case "5":
                    {
                        DataAtual.Run();
                    }
                    break;
                default:
                    {
                        return;
                    }
            }
            Console.WriteLine("");
        }
    }
}