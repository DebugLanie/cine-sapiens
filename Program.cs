using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("╭──────୨୧ · · ✧ · · ୨୧──────╮");
        Console.WriteLine("         Cine-Sapiens         ");
        Console.WriteLine("╰──────୨୧ · · ✧ · · ୨୧──────╯");
        Console.Write("Quantos ingressos?");
        int n = int.Parse(Console.ReadLine());

        Console.Write("Meia entrada? (s/n)");
        bool meia = Console.ReadLine().ToLower() == "s";

        double total = n * (meia ? 12 : 24);
        if (n >= 4)
        {
            total = total * 0.90;
            Console.WriteLine("Desconto de 10% aplicado!");
        }

        Console.WriteLine($"\nTotal: R$: {total:F2}");

        Console.WriteLine("\n1 - PIX (5% off)");
        Console.WriteLine("2 - Cartão");
        Console.WriteLine("Opção: ");

        string opcao = Console.ReadLine();

        if (opcao == "1")
            Console.WriteLine($"Pix: R$ {total:F2} - Chave Joaozinho@gmail.com");
        else if (opcao == "2")
            Console.WriteLine($"Cartão: R$ {total:F2} - Aprovado!");
        else
            Console.WriteLine("Opção inválida!");

        Console.WriteLine(" \nBom Filme!");
    }
}
