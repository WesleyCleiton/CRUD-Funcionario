using System;
using System.Globalization;

namespace Funcionario
{
    public class Gerenciador
    {

        List<Funcionario> funcionarios = new List<Funcionario>();//Criação de uma lista vazia de funcionarios

        public void AdicionarFuncionario()
        {
            Console.WriteLine("### CADASTRAR FUNCIONARIO ###\n");

            Console.Write("Quantos funcionarios serão cadastrados? ");//informa quantos funcioanrios serao adicionados na lista
            int adicionarFuncionario = int.Parse(Console.ReadLine());

            for (int i = 1; i <= adicionarFuncionario; i++)
            {
                Console.WriteLine("\nFuncionario #" + i + ":");

                Console.Write("ID: ");//adiciona o id
                int id = int.Parse(Console.ReadLine());

                bool idExiste = false;

                foreach (Funcionario func in funcionarios)//e verifica se o ID existe ou nao na Lista
                {
                    if (func.Id == id)
                    {
                        idExiste = true;
                        break;
                    }
                }

                if (idExiste)// se existir retorna true com a menssagem 
                {
                    Console.WriteLine("Id ja cadastrado");
                }
                else// se nao existir, o programa continua com o cadastro
                {
                    Console.Write("Nome: ");
                    string nome = Console.ReadLine();

                    Console.Write("Salario: ");
                    double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                    Funcionario funcionario = new(id, nome, salario);// adiciona o novo funcionario a lista
                    funcionarios.Add(funcionario);// funçao Add da lista
                }

            }
        }

        public void MostrarFuncionarios()
        {
            Console.WriteLine("### LISTA ATUALIZADA DE FUNCIONARIO ###\n");

            if (funcionarios.Count == 0)
            {
                Thread.Sleep(2000);
                Console.WriteLine("Buscando informações ... Aguarde ...");
                Thread.Sleep(3000);
                Console.WriteLine("Nenhum registro encontrado");
                return;
            }

            Thread.Sleep(2000);
            Console.WriteLine("Buscando informações ... Aguarde ...");
            Thread.Sleep(2000);

            foreach (Funcionario func in funcionarios)
            {
                Thread.Sleep(2000);
                Console.WriteLine(func);  
            }       
        }

        public void AtualizarSalario()
        {
            Console.WriteLine("### ATUALIZAR SALARIO ###\n");

            Console.WriteLine("Digite o ID que recebera aumento de salario: ");// busca o id do funcionario que tera aumento salarial
            int buscaPorId = int.Parse(Console.ReadLine());

            Funcionario incrementoPorId = funcionarios.Find(x => x.Id == buscaPorId);//O metodo FIND procura na lista e retorna o primeiro elemento que satisfaz a condição lambda

            if (incrementoPorId != null)//se renortar um ID true aplica-se a porcentagem, chamando o metodo IncrementoSalarial passando a porcentagem como argumento
            {
                Console.WriteLine("Qual a porcentagem: ");
                double porcentagem = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                incrementoPorId.IncrementoSalarial(porcentagem);
            }
            else { Console.WriteLine("Funcionario nao encontrado"); }// se o ID for False retorna a menssagem

        }

        public void DiminuirSalario()// busca o ID que terá diminuição do salario
        {
            Console.WriteLine("### REMOVER PORCENTAGEM SALARIAL ###\n");

            Console.WriteLine("Digite o ID que recebera diminuiçao de salario: ");//entra com um valor inteiro referente ao ID
            int buscaPorId = int.Parse(Console.ReadLine());

            Funcionario reducaoPorId = funcionarios.Find(x => x.Id == buscaPorId);//O metodo FIND procura na lista e retorna o primeiro elemento que satisfaz a condição lambda

            if (reducaoPorId != null)// Se a confição for diferente de nulo entra no if e retonar a pergunta de porcentagem
            {
                Console.WriteLine("Qual a porcentagem a ser descontada: ");
                double porcentagem = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                reducaoPorId.TirarSalario(porcentagem);
            }
            else { Console.WriteLine("Funcionario nao encontrado"); }
        }

        public void RemoverPorId()//Remove um usuario por meio do ID cadastrado
        {
            Console.WriteLine("### REMOVER FUNCIONARIO ###\n");

            Console.WriteLine("Digite o ID sera removido: ");
            int removerPorId = int.Parse(Console.ReadLine());

            Funcionario removerId = funcionarios.Find(x => x.Id == removerPorId);

            if (removerId != null)
            {
                Console.WriteLine("voce tem certeza que quer remover esse funcionario?(S/N");
                string resposta = Console.ReadLine();

                if (resposta.Equals("S", StringComparison.OrdinalIgnoreCase))
                {
                    funcionarios.Remove(removerId);
                    Console.WriteLine("Funcionario removido! Aperte uma tecla para voltar ao menu de opções ");
                }
            }
            else
            {
                Console.WriteLine("Funcionário não encontrado.");
            }

        }
        public void BuscarPorSalario()
        {

            while (true)
            {
                Console.WriteLine("### BUSCAR FUNCIONARIO POR SALARIO ###\n");

                Console.Write("Informe o valor do salario(ou tecle 0 para sair): ");
                double encontrarSalario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);


                if (encontrarSalario == 0)
                {
                    Thread.Sleep(2000);
                    Console.Write("\nPressione qualquer tecla para voltar ao menu");
                    break;
                }


                List<Funcionario> salarioEncontrado = funcionarios.FindAll(x => Math.Abs(x.Salario - encontrarSalario) < 0.01);

                if (salarioEncontrado.Count > 0)
                {
                    Console.WriteLine("Funcionarios encontrados");
                    foreach (Funcionario func in salarioEncontrado)
                    {
                        Console.WriteLine(func);

                    }
                    Console.WriteLine("\nPressione qualquer tecla para buscar outro salário...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine("Nenhum funcionário com esse salário.");
                    Thread.Sleep(2000);
                    Console.Clear();

                }
            }

        }
    }
}
