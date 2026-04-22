// Programa simples para calcular o tempo de download

Console.WriteLine("--- Tempo de Download ---\n");

// Entrada: tamanho do arquivo
Console.Write("Digite o tamanho do arquivo (em MB): ");
double tamanhoMB = Convert.ToDouble(Console.ReadLine());

// Entrada: velocidade da internet
Console.Write("Digite a velocidade da internet (em Mbps): ");
double velocidadeMbps = Convert.ToDouble(Console.ReadLine());

// Cálculo do tempo em minutos
// 1 MB = 8 megabits
double tempoMinutos = (tamanhoMB * 8) / velocidadeMbps / 60;

// Saída: resultado
Console.WriteLine("\n------------------------------------");
Console.WriteLine($"Tempo estimado de download: {tempoMinutos:N1} minutos");
Console.WriteLine("------------------------------------");
