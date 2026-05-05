using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO
{
    public class Gato : Animal
    {
        public override void comer()
        {
            Console.WriteLine($"Comeu sachê(whiskas)!!!");
        }

        public override void emitirSom()
        {
            Console.WriteLine("Miauuuuuuuuu: ");
        }
    }
}