using System;
using System.Security.Cryptography.X509Certificates;

namespace CaixaSupermercado
{
    class Caixa
    {
        public static List<string> Nomes = new List<string>();
        public static List<short> Valores = new List<short>();
        static short total = 0;
        public static void Main(string[] args)
        {
            Console.Clear();

            Console.WriteLine("====== Welcome to ZanBle Market ======\n");
            Thread.Sleep(500);

            Console.WriteLine("**** Compras a partir de R$ 100,00 desconto de 10% ****\n");
            Thread.Sleep(500);

            Console.WriteLine("Seu atendimento já será iniciado...");
            Thread.Sleep(2000);

            Menu();
        }

        public static void Menu() 
        {
            Console.Clear();

            Console.WriteLine("O que você deseja realizar?\n");
            Console.WriteLine("1 - Cadastrar produtos\n2 - Pagamento\n3 - Resumo\n4 - Sair");

            short resposta = short.Parse(Console.ReadLine());

            switch (resposta)
            {
                case 1: Cadastrar(); break;
                case 3: Resumo(); break;
                default: break;
            }
        }

        public static void Cadastrar()
        {
            Console.Clear();
            Console.WriteLine("Quantos produtos você deseja cadastrar?");
            short quantidadeProduto = short.Parse(Console.ReadLine());

            for (int i = 0; i < quantidadeProduto; i++)
            {
                Console.WriteLine("Nome do produto:\n");
                string produto = Console.ReadLine();
                Nomes.Add(produto);

                Console.WriteLine("Valor em reais:\n");

                short respostaUsuario = short.Parse(Console.ReadLine());

                Valores.Add(respostaUsuario);
                total = (short)(total + respostaUsuario);

                Valores.Add(respostaUsuario);
            }

            Console.Clear();

            Console.WriteLine("Seus produtos e valores foram cadastrados");
            Thread.Sleep(3000);

            Menu();
        }

        public static void Resumo()
        {
            Console.Clear();

            Console.WriteLine("====== Resumo da sua compra ======\n");

            ///short total = ;
            if (total >= 100)
            {
                Console.WriteLine("Você recebeceu um desconto de 10%!!");

                Console.WriteLine($"Valor total da sua compra: R$ {total}");
            }
            else
            {
                Console.WriteLine("Você não garantiou o cupom de 10%.");
                Console.WriteLine($"Valor total da sua compra: R$ {total}");

            }
                



                short cont = 1;
            foreach (String nomes in Nomes)
            {
                Console.WriteLine($"{cont} - {nomes}");
                cont++;
            }
            Thread.Sleep(4000);

            Menu();
        }
    }
}