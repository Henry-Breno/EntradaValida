int numero = -1;

while (numero < 0 || numero > 9)
{
    Console.Write("Digite um número entre 1 e 9 (ou 0 para cancelar): ");
    numero = int.Parse(Console.ReadLine()!);

    if (numero < 0 || numero > 9)
    {
        Console.WriteLine("Número inválido! Digite novamente.\n");
    }
}

if (numero == 0)
{
    Console.WriteLine("Operação cancelada.");
}
else
{
    Console.WriteLine($"Número {numero} selecionado com sucesso!");
}
