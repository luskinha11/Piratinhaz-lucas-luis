using System;

namespace PiratasDoValeDoSilicio
{
    class Program
    {
        static void Main(string[] args)
        {
            SteveJobs jobs = new SteveJobs
            {
                Nome = "Steve Jobs",
                Idade = 56,
                Empresa = "Apple"
            };

            BillGates gates = new BillGates
            {
                Nome = "Bill Gates",
                Idade = 65,
                Produto = "Windows"
            };

            SteveWozniak woz = new SteveWozniak
            {
                Nome = "Steve Wozniak",
                Idade = 71,
                Projeto = "Apple I"
            };

            Console.WriteLine("=== STEVE JOBS ===");
            jobs.Falar();
            jobs.CriarProduto();
            jobs.Inspirar();

            Console.WriteLine("\n=== BILL GATES ===");
            gates.Falar();
            gates.CriarProduto();
            gates.DoarDinheiro();

            Console.WriteLine("\n=== WOZNIAK ===");
            woz.Falar();
            woz.CriarProduto();
            woz.Programar();
        }
    }
}