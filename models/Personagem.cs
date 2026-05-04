using System;

namespace PiratasDoValeDoSilicio
{
    public abstract class Personagem
    {
        // Encapsulamento (propriedades)
        private string nome;
        private int idade;

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public int Idade
        {
            get { return idade; }
            set { idade = value; }
        }

        // Método abstrato (OBRIGA as classes filhas a implementar)
        public abstract void CriarProduto();

        // Método virtual (pode ser sobrescrito = POLIMORFISMO)
        public virtual void Falar()
        {
            Console.WriteLine($"{Nome} diz: Vamos mudar o mundo!");
        }
    }
}