using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO
{
    public abstract class Animal
    {
        public string nome;
        public int idade;
        public string raca;
        public string cor;

        //virtual = o metodo sera sobreescrito
        public virtual void emitirSom()
        {
            Console.WriteLine("O animal faz um som");
        }
        public void mostrarDados()
        {
            Console.WriteLine($"O animal do nome: {nome}, cor (cor) tem {idade} anos");
        }

        public abstract void comer();
    }
}