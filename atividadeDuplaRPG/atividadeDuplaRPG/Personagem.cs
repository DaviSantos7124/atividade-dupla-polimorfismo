using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atividadeDuplaRPG
{
    class Personagem
    {
        private string nome;
        private int nivel;
        private int vida;
        private double dano;
        private string tipoAtaque;
        public Personagem()
        {
            nome = null;
            nivel = 0;
            vida = 0;
            dano = 0;
            tipoAtaque = null;
        }
        public Personagem(string nome, int nivel, int vida, double dano, string tipoAtaque)
        {
            this.nome = nome;
            this.vida = vida;
            this.dano = dano;
            this.nivel = nivel;
            this.tipoAtaque = tipoAtaque;
        }

        public virtual string atacar()
        {
            double danodoAtaque = calcularDano();
            return ("O personagem atacou e deu "+ danodoAtaque);
        }
        public virtual string usarHabilidade()
        {
            return ("O personagem usou a habilidade");
        }
        public double calcularDano()
        {
            Random rand = new Random();
            double min = 1.0;
            double max = 1.5;
            double multiplicador = min+ (rand.NextDouble() * (max-min));
            return this.dano * multiplicador;
        }

        public void setnome(string nome)
        {
            this.nome = nome;
        }

        public string getnome ()
        {
            return nome;
        }

        public void setnivel(int nivel)
        {
            this.nivel = nivel;
        }

        public int getnivel()
        {
            return nivel;
        }

        public void setvida(int vida)
        {
            this.vida = vida;
        }

        public int getvida()
        {
            return vida;
        }

        public void setdano(double dano)
        {
            this.dano = dano;
        }

        public double getdano()
        {
            return dano;
        }
        public void settipoataque(string tipoAtaque)
        {
            this.tipoAtaque = tipoAtaque;
        }
        public string gettipoataque()
        {
            return tipoAtaque;
        }
    }
}
