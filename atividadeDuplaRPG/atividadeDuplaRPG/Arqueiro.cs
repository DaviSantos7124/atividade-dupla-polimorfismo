using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeDuplaRPG
{
    class Arqueiro : Personagem
    {
        public Arqueiro(string nome, int nivel, int vida, double dano, string tipoAtaque)
            : base(nome, nivel, vida, dano, tipoAtaque) { }
        public Arqueiro() : base() { }

        public override string atacar()
        {
            double danodoAtaque = calcularDano();
            return "O arqueiro deu uma flechada no inimigo e deu " + danodoAtaque.ToString("F2") + "de dano";
        }
        public override string usarHabilidade()
        {
            return "O arqueiro jogou uma flecha envenenada no inimigo";
        }
    }
}
