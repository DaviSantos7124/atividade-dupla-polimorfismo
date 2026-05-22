using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeDuplaRPG
{
    class Mago : Personagem
    {
        public override string atacar()
        {
            double danodoAtaque = calcularDano();
            return "O mago jogou magia nos inimigos e deu: "+ danodoAtaque.ToString("F2")+ " de dano";
        }
        public override string usarHabilidade()
        {
            return "o mago jogou uma bola de fogo no inimigo";
        }
    }
}
