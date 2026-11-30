
namespace CaixaEletronicoCSharp
{
    public abstract class Conta
    {
        // Atributos da conta
        public string Numero { get; set; }
        public string Titular { get; set; }
        public double Saldo { get; protected set; }

        // Construtor
        public Conta(string numero, string titular, double saldoInicial)
        {
            Numero = numero;
            Titular = titular;
            Saldo = saldoInicial;
        }

        // Método para depositar
        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Console.WriteLine("Depósito realizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Valor inválido!");
            }
        }

        // Método abstrato para saque
        public abstract bool Sacar(double valor);

        // Consultar saldo
        public double ConsultarSaldo()
        {
            return Saldo;
        }

        // Exibir dados
        public virtual void ExibirDados()
        {
            Console.WriteLine("Número: " + Numero);
            Console.WriteLine("Titular: " + Titular);
            Console.WriteLine("Saldo: R$ " + Saldo.ToString("F2"));
        }
    }
}
