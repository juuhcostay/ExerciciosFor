int n;
int fatorial = 1;

Console.Write("Digite um número: ");
n = int.Parse(Console.ReadLine());

for (int i = 1; i <= n; i++)
{
    fatorial *= i;
}

Console.WriteLine($"Fatorial = {fatorial}");
