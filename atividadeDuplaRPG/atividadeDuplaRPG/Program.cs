using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeDuplaRPG
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            Personagem mago = new Mago();
            mago.setnome("Mago forte");
            mago.setnivel(12);
            mago.setvida(66);
            mago.setdano(Convert.ToDouble(rand.Next(40, 60)));
            mago.settipoataque("Longa distância");
            Personagem guerreiro = new Guerreiro();
            guerreiro.setnome("Guerreiro bom");
            guerreiro.setnivel(15);
            guerreiro.setvida(90);
            guerreiro.setdano(100);
            guerreiro.settipoataque("Corpo-a-corpo");
            Personagem arqueiro = new Arqueiro();
            arqueiro.setnome("Arqueiro olho bom");
            arqueiro.setnivel(13);
            arqueiro.setvida(70);
            arqueiro.setdano(60);
            arqueiro.settipoataque("Longa distância");
           
            Console.WriteLine(mago.getnome());
            Console.WriteLine(mago.getdano());
            Console.WriteLine(mago.());
            Console.WriteLine(mago.atacar());
            Console.WriteLine(mago.atacar());
            Console.ReadKey();
        }
    }
}
