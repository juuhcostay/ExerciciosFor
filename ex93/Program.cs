double graos = 1;
double total = 1;

for(int i = 2; i <= 64; i++)
{
    total = graos * i;
    graos *= 2;
}
Console.WriteLine("total de graos:" + total);