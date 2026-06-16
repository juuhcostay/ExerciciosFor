int A, B;

for (int i = 1; i <= 10; i++)
{
    Console.Write("Digite valor inteiro para A");
    A = int.Parse(Console.ReadLine());
    Console.Write("Digite valor inteiro para B");
B = int.Parse(Console.ReadLine());
Console.WriteLine($"O resto da divisao de {A} por {B} é {A % B}");
}


Console.WriteLine("Nao executar nenhuma vez; ");

for (int i = 0; i < 0; i++)
{
    Console.Write("Digite valor inteiro para A");
    A = int.Parse(Console.ReadLine());
    Console.Write("Digite valor inteiro para B");
    B = int.Parse(Console.ReadLine());
    Console.WriteLine($"O resto da divisao de {A} por {B} é {A % B}");
}


Console.WriteLine("Nao executar nenhuma vez; ");

for (int i = 0; i < 2; i++)
{
    for (int x = 0; x < 50; x++)
    {

        Console.Write("Digite valor inteiro para A");
        A = int.Parse(Console.ReadLine());
        Console.Write("Digite valor inteiro para B");
        B = int.Parse(Console.ReadLine());
        Console.WriteLine($"O resto da divisao de {A} por {B} é {A % B}");
    }
}


Console.WriteLine("Digite o numero de vezes que o programa deve rodar: ");
int num = int.Parse(Console.ReadLine());

for (int i = 1; i <= num; i++)
{
    Console.Write("Digite valor inteiro para A");
    A = int.Parse(Console.ReadLine());
    Console.Write("Digite valor inteiro para B");
    B = int.Parse(Console.ReadLine());
    Console.WriteLine($"O resto da divisao de {A} por {B} é {A % B}");
}



