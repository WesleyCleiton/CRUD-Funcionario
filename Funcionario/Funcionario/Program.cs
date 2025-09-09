using System;
using System.Globalization;

namespace Funcionario
{
    class Program
    {
        static void Main(string[] args)
        {
            Gerenciador gerenciador = new Gerenciador();

            while (true)
            {
                Console.WriteLine(@"
                    █▀▀ ▄▀█ █▀▄ ▄▀█ █▀ ▀█▀ █▀█ █▀█   █▀▄ █▀▀   █▀▀ █░█ █▄░█ █▀▀ █ █▀█ █▄░█ ▄▀█ █▀█ █ █▀█
                    █▄▄ █▀█ █▄▀ █▀█ ▄█ ░█░ █▀▄ █▄█   █▄▀ ██▄   █▀░ █▄█ █░▀█ █▄▄ █ █▄█ █░▀█ █▀█ █▀▄ █ █▄█" + "\n");
                Console.WriteLine("#################################");

                Console.WriteLine("1 - Adicionar funcionario");
                Console.WriteLine("2 - Exibir Lista de funcionarios");
                Console.WriteLine("3 - Atualizar salario");
                Console.WriteLine("4 - Reduzir salario");
                Console.WriteLine("5 - Remover Funcionario da lista");
                Console.WriteLine("6 - Buscar Funcionario por salario");
                Console.WriteLine("0 - Sair do programa");

                Console.WriteLine("#################################");

                Console.Write("\nEscolha uma opção do menu: ");
                string opcaoEscolhida = Console.ReadLine();
                int opcao = int.Parse(opcaoEscolhida);

                switch (opcao)
                {
                    case 1:
                        Console.Clear();
                        gerenciador.AdicionarFuncionario();
                        Thread.Sleep(2000);
                        Console.WriteLine("\nCadastrando funcionario no sistema ... Aguarde finalização ...");
                        Thread.Sleep(5000);
                        Console.WriteLine("\nFuncionario cadastrado! Aperte uma tecla para voltar ao menu de opções" + "");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 2:
                        Console.Clear();
                        gerenciador.MostrarFuncionarios();
                        Thread.Sleep(2000);
                        Console.WriteLine("\nLista Atualizada! Aperte uma tecla para voltar ao menu de opções" + "\n");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 3:
                        gerenciador.AtualizarSalario();
                        Thread.Sleep(2000);
                        Console.WriteLine("\nAtualizando o salario do funcionario no sistema ... Aguarde finalização ...");
                        Thread.Sleep(5000);
                        Console.WriteLine("\nSalario atualizado! Aperte uma tecla para voltar ao menu de opções " + "\n");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 4:
                        gerenciador.DiminuirSalario();
                        Thread.Sleep(2000);
                        Console.WriteLine("\nAtualizando o salario do funcionario no sistema ... Aguarde finalização ...");
                        Thread.Sleep(5000);
                        Console.WriteLine("\nSalario atualizado! Aperte uma tecla para voltar ao menu de opções " + "\n");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 5:
                        Console.Clear();
                        gerenciador.RemoverPorId();
                        Thread.Sleep(2000);
                        Console.WriteLine("\nBuscando informações do funcionario no sistema ... Aguarde finalização ...");
                        Thread.Sleep(5000);
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 6:
                        gerenciador.BuscarPorSalario();
                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 0:
                        Console.Write("Voce quer mesmo sair do programa? digite S/N: ");
                        string resposta = Console.ReadLine();


                        if (resposta.Equals("S", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine("Encerrando Programa ...");
                            Thread.Sleep(5000);
                            Console.WriteLine("Programa em C# finalizado!");
                            return;

                        }
                        else
                        {
                            Console.Write("Que bom que vai continuar, vamos voltar ao menu");
                            Thread.Sleep(2000);
                            Console.Clear();
                        }
                        break;

                    default:
                        Console.Write("\nOpção invalida, Aperte uma tecla para voltar ao menu de opções");
                        Thread.Sleep(2000);
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }
        }

    }
}