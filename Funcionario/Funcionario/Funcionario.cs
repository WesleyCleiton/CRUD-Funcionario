using System.Globalization;

namespace Funcionario
{
    public class Funcionario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public double Salario { get; private set; }

        public Funcionario(int id, string nome, double salario)
        {
            Id = id;
            Nome = nome;
            Salario = salario;
        }

        public void IncrementoSalarial(double porcentagem)
        {
            Salario += Salario * (porcentagem / 100.0);
        }

        public void TirarSalario(double porcentagem)
        {
            if (Salario - (Salario * (porcentagem / 100.0)) >= 0)
                Salario -= Salario * (porcentagem / 100.0);
            else
                Console.WriteLine("Desconto inválido: salário não pode ser negativo.");

        }

        public override string ToString()
        {
            return
                Id + ", "
                + Nome + ", R$ "
                + Salario.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
