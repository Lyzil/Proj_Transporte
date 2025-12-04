using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj_Transporte
{
    internal class Viagem
    {
        private Garagem origem, destino;
        int passageiros;

        public Viagem(Garagem origem, Garagem destino, int passageiros)
        {
            Origem = origem;
            Destino = destino;
            Passageiros = passageiros;
        }
        public int Passageiros { get => passageiros; set => passageiros = value; }
        internal Garagem Origem { get => origem; set => origem = value; }
        internal Garagem Destino { get => destino; set => destino = value; }
    }
}
