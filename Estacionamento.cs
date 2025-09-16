using System;
using System.Collections.Generic;

namespace EstacionamentoDIO
{
    public class Estacionamento
    {
        private decimal precoInicial;
        private decimal precoPorHora;
        private List<string> veiculos = new();

        public Estacionamento(decimal precoInicial, decimal precoPorHora)
        {
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public void AdicionarVeiculo(string placa)
        {
            if (string.IsNullOrWhiteSpace(placa))
                throw new ArgumentException("Placa inválida.");

            veiculos.Add(placa.Trim().ToUpper());
        }

        // Retorna true se removeu, e devolve o valor a pagar via out
        public bool RemoverVeiculo(string placa, int horas, out decimal valorAPagar)
        {
            var placaNormalizada = placa.Trim().ToUpper();
            if (!veiculos.Contains(placaNormalizada))
            {
                valorAPagar = 0;
                return false;
            }

            valorAPagar = precoInicial + (precoPorHora * horas);
            veiculos.Remove(placaNormalizada);
            return true;
        }

        public IReadOnlyList<string> ListarVeiculos()
        {
            return veiculos.AsReadOnly();
        }
    }
}
