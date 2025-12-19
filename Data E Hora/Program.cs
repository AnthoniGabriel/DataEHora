using System;
using System.Globalization;

namespace DataEHora;

class Program
{
    static void Main()
    {
        CultureInfo culturaBr = new CultureInfo("pt-BR");
        DateTime agora = DateTime.Now;

        Console.WriteLine("Escolha o formato de exibição da data:\n");
        Console.WriteLine("1 - Formato completo");
        Console.WriteLine("2 - Data simples (DD/MM/AAAA)");
        Console.WriteLine("3 - Hora (24h)");
        Console.WriteLine("4 - Data com mês por extenso");

        Console.Write("\nOpção escolhida: ");
        string formato = Console.ReadLine();

        switch (formato)
        {
            case "1":
                Console.WriteLine(agora.ToString("\ndddd, dd 'de' MMMM 'de' yyyy HH:mm:ss", culturaBr));
                break;
            case "2":
                Console.WriteLine(agora.ToString("\ndd/MM/yyyy"));
                break;
            case "3":
                Console.WriteLine(agora.ToString("\nHH:mm:ss"));
                break;
            case "4":
                Console.WriteLine(agora.ToString("\ndd 'de' MMMM 'de' yyyy", culturaBr));
                break;
            default:
                Console.WriteLine("\nOpção inválida.");
                break;
        }
       
    }
}