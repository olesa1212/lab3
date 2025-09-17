Console.WriteLine("введите конечное число");
int a = Convert.ToInt32(Console.ReadLine());
int s = 0;
for (int i = 2; i <=a ; i+=2)
{
        s += i;
}
Console.WriteLine(s);
