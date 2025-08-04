using System;
using System.Globalization;
namespace MyApp
{
    internal class ExercicioProposto11
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=============================");
            Console.WriteLine("     Torres's Lanchonete     ");
            Console.WriteLine("=============================");
            Console.WriteLine("---------- Cardapio ---------");
            Console.WriteLine("-----------------------------");
            Console.WriteLine("1   Cachorro Quente   R$ 4,00");
            Console.WriteLine("2   X-Salada          R$ 4,50");
            Console.WriteLine("3   X-Bacon           R$ 5,00");
            Console.WriteLine("4   Torra simples     R$ 2,00");
            Console.WriteLine("5   Refrigerante      R$ 1,50");
            Console.WriteLine("=============================");

            Console.Write("Digite o codigo do item e a quantidade: ");
            string[] pedito = Console.ReadLine().Split(' ');
            int codigo = int.Parse(pedito[0]);
            int quantidade = int.Parse(pedito[1]);
            double preco = 0;
            if (codigo == 1)
            {
                preco = 4.00 * quantidade;
                Console.WriteLine($"Valor total do pedido: {preco.ToString("F2", CultureInfo.InvariantCulture)}");
            }
            else if (codigo == 2)
            {
                preco = 4.50 * quantidade;
                Console.WriteLine($"Valor total do pedido: {preco.ToString("F2", CultureInfo.InvariantCulture)}");
            }
            else if (codigo == 3)
            {
                preco = 5.00 * quantidade;
                Console.WriteLine($"Valor total do pedido: {preco.ToString("F2", CultureInfo.InvariantCulture)}");
            }
            else if (codigo == 4)
            {
                preco = 2.00 * quantidade;
                Console.WriteLine($"Valor total do pedido: {preco.ToString("F2", CultureInfo.InvariantCulture)}");
            }
            else if (codigo == 5)
            {
                preco = 1.50 * quantidade;
                Console.WriteLine($"Valor total do pedido: {preco.ToString("F2", CultureInfo.InvariantCulture)}");
            }
            else
            {
                Console.WriteLine("Codigo invalido!");

            }
        }
    }
}