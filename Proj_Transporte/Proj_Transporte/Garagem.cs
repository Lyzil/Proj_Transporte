using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj_Transporte
{
    internal class Garagem
    {
        private int id;
        private string nome;
        private Stack<Veiculo> veiculos;
        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        internal Stack<Veiculo> Veiculos { get => veiculos; set => veiculos = value; }
        public Garagem(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public Garagem(int id) : this(id, "") { }
        public Garagem() : this(-1, "") { }
        public bool adicionarVeiculo(Veiculo v) 
        {
            foreach (var veiculo in veiculos)
            {
                if (veiculo.Id == v.Id)
                {
                    return false;
                }
            }
            veiculos.Push(v);
            return true;
        }
        public Veiculo removeVeiculo()
        {
            return Veiculos.Count > 0 ? Veiculos.Pop() : null;
        }
        public void listarVeiculo()
        {
            foreach(var veiculo in veiculos)
            {
                Console.WriteLine($"Id: {veiculo.Id} | capacidade: {veiculo.Capacidade} | Passageiros: {veiculo.QtdeTotalPassageiros} | Estado: {(veiculo.EmViagem ? "em viagem" : "repouso")}");
            }
        }
    }
}
