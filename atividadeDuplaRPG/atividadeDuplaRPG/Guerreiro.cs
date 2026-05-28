using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeDuplaRPG
{
    class Guerreiro : Personagem
    {
        public Guerreiro() : base() { }
        public Guerreiro(string nome, int nivel, int vida, double dano, string tipoAtaque)
            : base(nome, nivel, vida, dano, tipoAtaque) { }
        public override string atacar()
        {

            double danodoAtaque = calcularDano();
            return ("O guerreiro atacou com sua espada e deu: " + danodoAtaque.ToString("F2") + " de dano");
        }
        public override string usarHabilidade()
        {
            return "O guerreiro usou sua fúria para atrair os inimigos";
        }
    }
}
