using System;

internal class Program
{
    private static void Main(string[] args)
    {
        // --- DECLARAÇÃO DE VARIÁVEIS ---
        // Usamos double para preços devido às casas decimais.
        // bool 'consulta' serve como um "interruptor" para o laço de repetição.
        double orcamento, valorProcessador, valorGPU, valorRam, valorSSD, valorFonte, valorGabinete, valorMOBO, valorTotal, gargaloLimite;
        int novaCompra;
        bool consulta = true;

        // --- ESTRUTURA DE REPETIÇÃO (LOOP) ---
        // O loop 'while' permite que o usuário faça várias simulações sem fechar o programa.
        // A condição (consulta) significa: "Enquanto consulta for true, repita o bloco abaixo".
        while (consulta)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("    SIMULADOR DE ORÇAMENTO PC GAMER     ");
            Console.WriteLine("========================================\n");

            // --- ENTRADA DE DADOS ---
            // Coleta os valores e converte de string (texto) para double (número).
            Console.Write("Digite o seu orçamento total: R$ ");
            orcamento = double.Parse(Console.ReadLine());

            Console.Write("Valor do Processador: R$ ");
            valorProcessador = double.Parse(Console.ReadLine());

            Console.Write("Valor da Placa de Vídeo (GPU): R$ ");
            valorGPU = double.Parse(Console.ReadLine());

            Console.Write("Valor da Memória RAM: R$ ");
            valorRam = double.Parse(Console.ReadLine());

            Console.Write("Valor do SSD: R$ ");
            valorSSD = double.Parse(Console.ReadLine());

            Console.Write("Valor da Fonte: R$ ");
            valorFonte = double.Parse(Console.ReadLine());

            Console.Write("Valor do Gabinete: R$ ");
            valorGabinete = double.Parse(Console.ReadLine());

            Console.Write("Valor da Placa-mãe (MOBO): R$ ");
            valorMOBO = double.Parse(Console.ReadLine());

            // --- PROCESSAMENTO DE DADOS ---
            // Somamos todos os componentes para obter o custo total.
            valorTotal = valorProcessador + valorGPU + valorRam + valorSSD + valorFonte + valorGabinete + valorMOBO;

            // Calculamos o limite de 40% do processador para verificar equilíbrio de hardware.
            gargaloLimite = valorProcessador * 0.40;

            // --- LÓGICA DE NEGÓCIO: ORÇAMENTO ---
            // Verifica se o usuário tem dinheiro suficiente.
            if (valorTotal > orcamento)
            {
                Console.WriteLine($"\n[!] ATENÇÃO: O custo (R$ {valorTotal:F2}) excede seu orçamento!");
                Console.WriteLine($"Faltam: R$ {valorTotal - orcamento:F2}");
            }
            else
            {
                Console.WriteLine($"\n[OK] Orçamento aprovado! Sobra: R$ {orcamento - valorTotal:F2}");
            }

            // --- LÓGICA DE NEGÓCIO: GARGALO ---
            // Se a GPU custar menos que 40% do processador, o sistema sugere uma troca.
            if (valorGPU < gargaloLimite)
            {
                Console.WriteLine("\n[ALERTA DE DESEMPENHO]");
                Console.WriteLine("Sua GPU está muito abaixo do nível do processador (Gargalo detectado).");
                Console.WriteLine("Deseja atualizar o valor da GPU?\n1 - Sim\n2 - Não");

                int respostaGargalo = int.Parse(Console.ReadLine());

                if (respostaGargalo == 1)
                {
                    Console.Write("Digite o novo valor da GPU: R$ ");
                    valorGPU = double.Parse(Console.ReadLine());

                    // Recalculamos o total, pois um dos valores mudou.
                    valorTotal = valorProcessador + valorGPU + valorRam + valorSSD + valorFonte + valorGabinete + valorMOBO;
                }
            }

            // --- FINALIZAÇÃO E CONTROLE DO LOOP ---
            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine($"VALOR FINAL DA CONFIGURAÇÃO: R$ {valorTotal:F2}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Deseja finalizar o sistema?\n1 - Sim (Encerrar)\n2 - Não (Nova Cotação)");

            novaCompra = int.Parse(Console.ReadLine());

            if (novaCompra == 1)
            {
                Console.WriteLine("\nSistema encerrado. Boa montagem!");
                // Mudando para false, o 'while' lá no topo para de rodar.
                consulta = false;
            }
            else
            {
                // Limpa o console para a próxima cotação não ficar poluída.
                Console.Clear();
            }
        }   
    }
}