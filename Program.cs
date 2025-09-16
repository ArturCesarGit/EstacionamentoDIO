using System;

namespace EstacionamentoDIO
{
    class Program
    {
        static void Main(string[] args)
        {
            // Valores padrão (mude se quiser)
            var estacionamento = new Estacionamento(precoInicial: 5m, precoPorHora: 2m);

            while (true)
            {
                Console.WriteLine("\n=== Sistema de Estacionamento (DIO) ===");
                Console.WriteLine("1 - Adicionar veículo");
                Console.WriteLine("2 - Remover veículo");
                Console.WriteLine("3 - Listar veículos");
                Console.WriteLine("4 - Sair");
                Console.Write("Opção: ");

                var opc = Console.ReadLine()?.Trim();

                switch (opc)
                {
                    case "1":
                        Console.Write("Digite a placa do veículo: ");
                        var placa = Console.ReadLine();
                        try
                        {
                            estacionamento.AdicionarVeiculo(placa);
                            Console.WriteLine("Veículo adicionado com sucesso.");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Erro: {ex.Message}");
                        }
                        break;

                    case "2":
                        Console.Write("Digite a placa do veículo a remover: ");
                        var placaRem = Console.ReadLine();
                        Console.Write("Quantas horas permaneceu? ");
                        var horasStr = Console.ReadLine();
                        if (!int.TryParse(horasStr, out int horas) || horas < 0)
                        {
                            Console.WriteLine("Entrada de horas inválida.");
                            break;
                        }

                        if (estacionamento.RemoverVeiculo(placaRem, horas, out decimal valor))
                        {
                            Console.WriteLine($"Veículo {placaRem.Trim().ToUpper()} removido. Total a pagar: R$ {valor:F2}");
                        }
                        else
                        {
                            Console.WriteLine("Desculpe, esse veículo não está estacionado aqui.");
                        }
                        break;

                    case "3":
                        var lista = estacionamento.ListarVeiculos();
                        if (lista.Count == 0)
                            Console.WriteLine("Não há veículos estacionados.");
                        else
                        {
                            Console.WriteLine("Veículos estacionados:");
                            foreach (var v in lista) Console.WriteLine($"- {v}");
                        }
                        break;

                    case "4":
                        Console.WriteLine("Encerrando... até mais!");
                        return;

                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }
    }
}
