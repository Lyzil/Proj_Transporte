using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proj_Transporte
{
    internal class SistemaDeTransporte
    {
        private List<Veiculo> veiculoList;
        private List<Garagem> garagemList;
        private List<Viagem> viagemList;
        private bool jornadaIniciada;
        public SistemaDeTransporte(List<Veiculo> veiculoList, List<Garagem> garagemList, List<Viagem> viagemList, bool jornadaIniciada)
        {
            VeiculoList = veiculoList;
            GaragemList = garagemList;
            ViagemList = viagemList;
            JornadaIniciada = jornadaIniciada;
        }
        public bool JornadaIniciada { get => jornadaIniciada; set => jornadaIniciada = value; }
        internal List<Veiculo> VeiculoList { get => veiculoList; set => veiculoList = value; }
        internal List<Garagem> GaragemList { get => garagemList; set => garagemList = value; }
        internal List<Viagem> ViagemList { get => viagemList; set => viagemList = value; }
        public void CadastrarVeiculo(Veiculo veiculo)
        {
            if (!jornadaIniciada) 
            {
                if (!VeiculoList.Contains(veiculo))
                {
                    VeiculoList.Add(veiculo);
                    Console.WriteLine("Adicionado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Falha ao adicionar!");
                }
            }
            else
            {
                Console.WriteLine("Não é possível cadastrar veículos com a jornada iniciada.");
            }

        }
        public Veiculo pesquisarVeiculo(Veiculo veiculo)
        {
            int id = VeiculoList.IndexOf(veiculo);
            if (id >= 0)
                return veiculo;
            return null;
        }
        public void CadastrarGaragem(Garagem garagem)
        {
            if (!jornadaIniciada)
            {
                if (!garagemList.Contains(garagem))
                {
                    garagemList.Add(garagem);
                    Console.WriteLine("Adicionado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Falha ao adicionar!");
                }
            }else
            {
                Console.WriteLine("Não é possível cadastrar garagens com a jornada iniciada.");
            }
        }
        public Garagem pesquisarGaragem(Garagem garagem)
        {
            int id = garagemList.IndexOf(garagem);
            if (id >= 0)
                return garagem;
            return null;
        }
        public void IniciarJornada(Veiculo veiculo)
        {
            if (!JornadaIniciada)
            {
                if (VeiculoList.Count > 0 && GaragemList.Count >= 2)
                {
                    JornadaIniciada = true;
                    DistribuirVeiculosEntreGaragens();
                    Console.WriteLine("Jornada iniciada com sucesso!");
                }
                else
                {
                    Console.WriteLine("Não é possível iniciar a jornada sem veículos ou garagens suficientes.");
                }
            }
            else
            {
                Console.WriteLine("Jornada já está iniciada.");
            }
        }
        public void EncerrarJornada(Veiculo veiculo)
        {
            if (JornadaIniciada)
            {
                JornadaIniciada = false;
                GerarRelatorio();
                Console.WriteLine("Jornada encerrada.");
            }
            else
            {
                Console.WriteLine("Jornada ainda não foi iniciada.");
            }
        }
        public void LiberarViagem(Garagem origem, Garagem destino)
        {
            if (origem.Veiculos.Count > 0) 
            {
                var veiculo = origem.removeVeiculo();
                if (veiculo != null)
                {
                    veiculo.iniciarViagem();
                    var viagem = new Viagem(origem, destino, veiculo.Capacidade);
                    ViagemList.Add(viagem);
                    Console.WriteLine($"Viagem do veículo {veiculo.Id} liberada de {origem.Nome} para {destino.Nome}.");
                }
            }
            else
            {
                Console.WriteLine("");
            }

        }
        public void ListarVeiculosNaGaragem(Garagem garagem)
        {
            Garagem garagemPesquisada = pesquisarGaragem(garagem);
            garagemPesquisada.listarVeiculo();
        }
        public int QuantidadeDeViagens(Garagem origem, Garagem destino)
        {
            return viagemList.Count;
        }
        public void ListarViagens(Garagem origem, Garagem destino)
        {

        }
        public void QuantidadeDePassageiros(Garagem origem, Garagem destino)
        {

        }
        private void DistribuirVeiculosEntreGaragens()
        {
            var garagem1 = GaragemList[0];
            var garagem2 = GaragemList[1];
            int i = 0;

            foreach (var veiculo in VeiculoList)
            {
                if (i % 2 == 0)
                {
                    garagem1.adicionarVeiculo(veiculo);
                }
                else
                {
                    garagem2.adicionarVeiculo(veiculo);
                }
                i++;
            }

            Console.WriteLine("Veículos distribuídos entre as garagens.");
        }
    }
}
