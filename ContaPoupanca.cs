
namespace CaixaEletronicoCSharp
{
    public class ContaPoupanca : Conta
    {
        // Taxa de juros
        public double TaxaJuros { get; set; }

        // Construtor
        public ContaPoupanca(
            string numero,
            string titular,
            double saldoInicial,
            double taxaJuros)
            : base(numero, titular, saldoInicial)
        {
            TaxaJuros = taxaJuros;
        }

        // Método para aplicar juros
        public void AplicarJuros()
        {
            double rendimento = Saldo * TaxaJuros / 100;
            Saldo += rendimento;

            Console.WriteLine(
                "Juros aplicados: R$ " + rendimento.ToString("F2"));
        }

        // Saque limitado ao saldo disponível
        public override bool Sacar(double valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= valor;

                Console.WriteLine("Saque realizado com sucesso!");
                return true;
            }
            else
            {
                Console.WriteLine("Saldo insuficiente!");
                return false;
            }
        }

        // Exibir dados da poupança
        public override void ExibirDados()
        {
            base.ExibirDados();

            Console.WriteLine(
                "Taxa de juros: " + TaxaJuros + "%");
        }
    }
}
