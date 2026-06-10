double bibliotecaCentralSaldo = 200;
double bibliotecaComunitariaSaldo = 80;

Console.WriteLine("Escolha a Biblioteca:");
Console.WriteLine("1 - Biblioteca Central");
Console.WriteLine("2 - Biblioteca Comunitária");
Console.Write("Digite: ");
int biblioteca = int.Parse(Console.ReadLine());

Console.Clear();

int opt = -1;

while (opt != 0)
{
    Console.WriteLine($"Biblioteca logada: {biblioteca}");
    Console.WriteLine("-------------");
    Console.WriteLine("1 - Inserir Livro");
    Console.WriteLine("2 - Remover Livro");
    Console.WriteLine("3 - Transferir Livro");
    Console.WriteLine("4 - Consultar Quantidade");
    Console.WriteLine("5 - Trocar Biblioteca");
    Console.WriteLine("0 - Sair");
    Console.Write("Digite: ");

    opt = int.Parse(Console.ReadLine());

    Console.Clear();

    switch (opt)
    {
        case 1:

            Console.Write("Insira a quantidade de livros: ");
            double inserir = double.Parse(Console.ReadLine());

            if (biblioteca == 1)
            {
                bibliotecaCentralSaldo += inserir;
            }
            else
            {
                bibliotecaComunitariaSaldo += inserir;
            }

            Console.WriteLine("Livro inserido com sucesso!");
            Console.ReadKey();
            Console.Clear();
            break;

        case 2:

            Console.Write("Insira a quantidade de livros que deseja remover: ");
            double remover = double.Parse(Console.ReadLine());

            if (biblioteca == 1)
            {
                if (remover <= bibliotecaCentralSaldo)
                {
                    bibliotecaCentralSaldo -= remover;
                    Console.WriteLine("Remoção realizada com sucesso!");
                }
                else
                {
                    Console.WriteLine("Estoque insuficiente!");
                }
            }
            else
            {
                if (remover <= bibliotecaComunitariaSaldo)
                {
                    bibliotecaComunitariaSaldo -= remover;
                    Console.WriteLine("Remoção realizada com sucesso!");
                }
                else
                {
                    Console.WriteLine("Estoque insuficiente!");
                }
            }

            Console.ReadKey();
            Console.Clear();
            break;

        case 3:

            Console.Write("Digite a quantidade de livros para transferência: ");
            double transferencia = double.Parse(Console.ReadLine());

            if (biblioteca == 1)
            {
                if (transferencia <= bibliotecaCentralSaldo)
                {
                    bibliotecaCentralSaldo -= transferencia;
                    bibliotecaComunitariaSaldo += transferencia;

                    Console.WriteLine("Transferência realizada para a Biblioteca Comunitária!");
                }
                else
                {
                    Console.WriteLine("Estoque insuficiente!");
                }
            }
            else
            {
                if (transferencia <= bibliotecaComunitariaSaldo)
                {
                    bibliotecaComunitariaSaldo -= transferencia;
                    bibliotecaCentralSaldo += transferencia;

                    Console.WriteLine("Transferência realizada para a Biblioteca Central!");
                }
                else
                {
                    Console.WriteLine("Estoque insuficiente!");
                }
            }

            Console.ReadKey();
            Console.Clear();
            break;

        case 4:

            if (biblioteca == 1)
            {
                Console.WriteLine($"Quantidade na Biblioteca Central: {bibliotecaCentralSaldo}");
            }
            else
            {
                Console.WriteLine($"Quantidade na Biblioteca Comunitária: {bibliotecaComunitariaSaldo}");
            }

            Console.ReadKey();
            Console.Clear();
            break;

        case 5:

            Console.WriteLine("Escolha a Biblioteca:");
            Console.WriteLine("1 - Biblioteca Central");
            Console.WriteLine("2 - Biblioteca Comunitária");
            Console.Write("Digite: ");

            biblioteca = int.Parse(Console.ReadLine());

            Console.WriteLine($"Agora você está na Biblioteca {biblioteca}");

            Console.ReadKey();
            Console.Clear();
            break;

        case 0:

            Console.WriteLine("Obrigado por utilizar nosso serviço!");
            Console.ReadKey();
            break;

        default:

            Console.WriteLine("Opção inválida!");
            Console.ReadKey();
            Console.Clear();
            break;
    }
}
