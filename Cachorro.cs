using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace POO
{
    public class Cachorro : Animal
    {
        public override void emitirSom()
        {
            Console.WriteLine("Au Au Au");
        }
        public override void comer()
        {
            Console.WriteLine($"Comeu biscoito!!!");
        }
    }
}