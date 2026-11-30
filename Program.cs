
using System;
using System.Collections.Generic;

namespace CaixaEletronicoCSharp
{
    internal class Program
    {
        static List<Conta> contas = new List<Conta>();
        // Histórico das transações
        static List<string> historico = new List<string>();
        static void Main(string[] args)
        {
            int opcao;

            do
            {
                Console.WriteLine("\n===== CAIXA ELETRÔNICO =====");
                Console.WriteLine("1 - Cadastrar Conta Corrente");
                Console.WriteLine("2 - Cadastrar Conta Poupança");
                Console.WriteLine("3 - Depositar");
                Console.WriteLine("4 - Sacar");
                Console.WriteLine("5 - Consultar Saldo");
                Console.WriteLine("6 - Aplicar Juros");
                Console.WriteLine("7 - Histórico de Transações");
                Console.WriteLine("0 - Sair");

                Console.Write("\nEscolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                    opcao = -1;

                switch (opcao)
                {
                    case 1:
                        CadastrarContaCorrente();
                        break;

                    case 2:
                        CadastrarContaPoupanca();
                        break;

                    case 3:
                        Depositar();
                        break;

                    case 4:
                        Sacar();
                        break;

                    case 5:
                        ConsultarSaldo();
                        break;

                    case 6:
                        AplicarJuros();
                        break;

                    case 7:
                        ExibirHistorico();
                        break;

                    case 0:
                        Console.WriteLine("Sistema encerrado!");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

            } while (opcao != 0);
        }

        static void CadastrarContaCorrente()
        {
            Console.Write("\nNúmero da conta: ");
            string numero = Console.ReadLine() ?? "";

            Console.Write("Nome do titular: ");
            string titular = Console.ReadLine() ?? "";

            Console.Write("Saldo inicial: ");
            if (!double.TryParse(Console.ReadLine(), out double saldo))
            {
                Console.WriteLine("Saldo inválido!");
                return;
            }

            Console.Write("Limite do cheque especial: ");
            if (!double.TryParse(Console.ReadLine(), out double limite))
            {
                Console.WriteLine("Limite inválido!");
                return;
            }

            ContaCorrente conta = new ContaCorrente(
                numero, titular, saldo, limite);

            contas.Add(conta);

            Console.WriteLine("\nConta corrente cadastrada com sucesso!");
        }

        static void CadastrarContaPoupanca()
        {
            Console.Write("\nNúmero da conta: ");
            string numero = Console.ReadLine() ?? "";

            Console.Write("Nome do titular: ");
            string titular = Console.ReadLine() ?? "";

            Console.Write("Saldo inicial: ");
            if (!double.TryParse(Console.ReadLine(), out double saldo))
            {
                Console.WriteLine("Saldo inválido!");
                return;
            }

            Console.Write("Taxa de juros (%): ");
            if (!double.TryParse(Console.ReadLine(), out double taxa))
            {
                Console.WriteLine("Taxa inválida!");
                return;
            }

            ContaPoupanca conta = new ContaPoupanca(
                numero, titular, saldo, taxa);

            contas.Add(conta);

            Console.WriteLine("\nConta poupança cadastrada com sucesso!");
        }



        static Conta BuscarConta()
        {
            Console.Write("\nDigite o número da conta: ");
            string numero = Console.ReadLine() ?? "";

            Conta conta = contas.Find(c => c.Numero == numero);

            if (conta == null)
            {
                Console.WriteLine("Conta não encontrada!");
            }

            return conta;
        }

        static void Depositar()
        {
            Conta conta = BuscarConta();

            if (conta == null) return;

            Console.Write("Valor do depósito: ");

            if (!double.TryParse(Console.ReadLine(), out double valor) || valor <= 0)
            {
                Console.WriteLine("Valor inválido!");
                return;
            }

            conta.Depositar(valor);

            historico.Add(
                $"Depósito de R$ {valor:F2} na conta {conta.Numero}");
        }

        static void Sacar()
        {
            Conta conta = BuscarConta();

            if (conta == null) return;

            Console.Write("Valor do saque: ");

            if (!double.TryParse(Console.ReadLine(), out double valor) || valor <= 0)
            {
                Console.WriteLine("Valor inválido!");
                return;
            }

            if (conta.Sacar(valor))
            {
                historico.Add(
                    $"Saque de R$ {valor:F2} na conta {conta.Numero}");
            }
        }

        static void ConsultarSaldo()
        {
            Conta conta = BuscarConta();

            if (conta == null) return;

            conta.ExibirDados();
        }

        static void AplicarJuros()
        {
            Conta conta = BuscarConta();

            if (conta == null) return;

            if (conta is ContaPoupanca poupanca)
            {
                poupanca.AplicarJuros();

                historico.Add(
                    $"Juros aplicados na conta {conta.Numero}");
            }
            else
            {
                Console.WriteLine(
                    "A aplicação de juros só é permitida na poupança.");
            }
        }

        static void ExibirHistorico()
        {
            Console.WriteLine("\n===== HISTÓRICO DE TRANSAÇÕES =====");

            if (historico.Count == 0)
            {
                Console.WriteLine("Nenhuma transação registrada.");
                return;
            }

            foreach (string transacao in historico)
            {
                Console.WriteLine(transacao);
            }
        }

    }
}