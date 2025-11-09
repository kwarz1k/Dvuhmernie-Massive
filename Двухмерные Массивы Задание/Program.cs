int[,] mas = new int[5, 5];
Random r = new Random();
int max = 0;
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
    {
        mas[i, j] = r.Next(-6, 9);
        Console.Write(mas[i, j] + "\t");
        if (Math.Abs(mas[i, j]) > max) max = Math.Abs(mas[i, j]);
    }
    Console.WriteLine();
}

Console.WriteLine($"\nМаксимум по модулю = {max}\n");
for (int i = 0; i < 5; i++)
{
    for (int j = 0; j < 5; j++)
        Console.Write($"{(double)mas[i, j] / max:F3}\t");
    Console.WriteLine();
}