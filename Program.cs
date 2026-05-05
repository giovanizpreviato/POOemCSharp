namespace POO;

class Program
{
    static void Main(string[] args)
    {
        // ContaBancaria conta = new ContaBancaria();
        // conta.Sacar(23);
        // conta.MostrarSaldo();

        Cachorro c1 = new Cachorro();
        c1.nome = "caramelo";
        c1.idade = 50;
        c1.raca = "indefinido";
        c1.cor = "Caramelo";
        c1.emitirSom();
        c1.mostrarDados();

        Console.WriteLine($"                                               ");        

        Gato g1 = new Gato();
        g1.nome = "Feijão";
        g1.idade = 9;
        g1.raca = "indefinido";
        g1.cor = "preto";
        g1.emitirSom();
        g1.mostrarDados();

        // Animal a1 = new Animal();
        // a1 nome = "batatinha";
    }
}
