using System;

namespace PiratasDoValeDoSilicio
{
    public class SteveWozniak : Personagem
    {
        public string Projeto { get; set; }

        public override void CriarProduto()
        {
            Console.WriteLine($"{Nome} desenvolveu o {Projeto}, focando na engenharia.");
        }

        public override void Falar()
        {
            Console.WriteLine($"{Nome} diz: Eu só queria construir computadores legais.");
        }

        public void Programar()
        {
            Console.WriteLine($"{Nome} está programando um novo sistema.");
        }
    }
}