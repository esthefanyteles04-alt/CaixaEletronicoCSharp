
namespace CaixaEletronicoCSharp
{
    public class ContaCorrente : Conta
    {
        // Limite do cheque especial
        public double LimiteChequeEspecial { get; set; }

        // Construtor
        public ContaCorrente(
            string numero,
            string titular,
            double saldoInicial,
            double limiteChequeEspecial)
            : base(numero, titular, saldoInicial)
        {
            LimiteChequeEspecial = limiteChequeEspecial;
        }

        // Método para realizar saque
        public override bool Sacar(double valor)
        {
            if (valor > 0 && valor <= Saldo + LimiteChequeEspecial)
            {
                Saldo -= valor;

                Console.WriteLine("Saque realizado com sucesso!");
                return true;
            }
            else
            {
                Console.WriteLine("Saldo e limite insuficientes!");
                return false;
            }
        }

        // Exibir dados da conta corrente
        public override void ExibirDados()
        {
            base.ExibirDados();

            Console.WriteLine(
                "Limite do cheque especial: R$ " +
                LimiteChequeEspecial.ToString("F2"));
        }
    }
}
