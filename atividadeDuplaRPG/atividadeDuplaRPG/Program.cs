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

            Personagem mago = new Mago("Mago forte", 12, 66, Convert.ToDouble(rand.Next(40, 60)), "Longa distância");
            Personagem guerreiro = new Guerreiro("Guerreiro bom", 15, 90, 100, "Corpo-a-corpo");
            Personagem arqueiro = new Arqueiro("Arqueiro olho bom", 13, 70, 60, "Longa distância");

            //mago
            Console.WriteLine("MAGO:");
            Console.WriteLine("Nome: " + mago.getnome());
            Console.WriteLine("Dano: " + mago.getdano());
            Console.WriteLine("Nível: " + mago.getnivel());
            Console.WriteLine(mago.atacar());
            Console.WriteLine(mago.usarHabilidade());
            Console.WriteLine("-----------------------------");

            // Guerreiro
            Console.WriteLine("GUERREIRO:");
            Console.WriteLine("Nome: " + guerreiro.getnome());
            Console.WriteLine("Dano: " + guerreiro.getdano());
            Console.WriteLine("Nível: " + guerreiro.getnivel());
            Console.WriteLine(guerreiro.atacar());
            Console.WriteLine(guerreiro.usarHabilidade());
            Console.WriteLine("-----------------------------");

            // Arqueiro
            Console.WriteLine("ARQUEIRO:");
            Console.WriteLine("Nome: " + arqueiro.getnome());
            Console.WriteLine("Dano: " + arqueiro.getdano());
            Console.WriteLine("Nível: " + arqueiro.getnivel());
            Console.WriteLine(arqueiro.atacar());
            Console.WriteLine(arqueiro.usarHabilidade());
            Console.WriteLine("-----------------------------");
            Console.ReadKey();

        }
    }
}
