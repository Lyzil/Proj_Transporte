using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj_Transporte
{
    internal class Veiculo
    {
        private int id;
        private int capacidade;
        private int qtdeTotalPassageiros;
        private bool emViagem;
        public int Id { get => id; set => id = value; }
        public int Capacidade { get => capacidade; set => capacidade = value; }
        public int QtdeTotalPassageiros { get => qtdeTotalPassageiros; set => qtdeTotalPassageiros = value; }
        public bool EmViagem { get => emViagem; set => emViagem = value; }
        public Veiculo(int id, int capacidade, int qtdePassageiros, bool emViagem)
        {
            Id = id;
            Capacidade = capacidade;
            QtdeTotalPassageiros = qtdePassageiros;
            EmViagem = emViagem;
        }
        public Veiculo(int id) : this(id, 0,0,false) {}

        public void iniciarViagem()
        {
            EmViagem = true;
        }
        public void finalizarViagem(int passageiros)
        {
            QtdeTotalPassageiros += passageiros;
            emViagem = false;
        }
    }
}
