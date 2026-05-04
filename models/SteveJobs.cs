using System;

namespace PiratasDoValeDoSilicio
{
    public class SteveJobs : Personagem
    {
        public string Empresa { get; set; }

        // Polimorfismo (override)
        public override void CriarProduto()
        {
            Console.WriteLine($"{Nome} criou produtos revolucionários na empresa {Empresa} como o Macintosh.");
        }

        public override void Falar()
        {
            Console.WriteLine($"{Nome} diz: Pessoas que são loucas o suficiente para achar que podem mudar o mundo, são as que mudam.");
        }

        public void Inspirar()
        {
            Console.WriteLine($"{Nome} está inspirando sua equipe.");
        }
    }
}