using System;

namespace PiratasDoValeDoSilicio
{
    public class BillGates : Personagem
    {
        public string Produto { get; set; }

        public override void CriarProduto()
        {
            Console.WriteLine($"{Nome} criou o {Produto}, dominando o mercado de software.");
        }

        public override void Falar()
        {
            Console.WriteLine($"{Nome} diz: Um computador em cada mesa e em cada casa.");
        }

        public void DoarDinheiro()
        {
            Console.WriteLine($"{Nome} está doando bilhões para caridade.");
        }
    }
}