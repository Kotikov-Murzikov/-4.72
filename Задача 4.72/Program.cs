
Console.Write("Введите x1: ");
double x1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите y1: ");
double y1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите w1: ");
double w1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите h1: ");
double h1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите x2: ");
double x2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите y2: ");
double y2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите w2: ");
double w2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите h2: ");
double h2 = Convert.ToDouble(Console.ReadLine());

double i1;
i1 = x1 + w1;
double i2;
i2 = x2 + w2;
double i3;
i3 = y1 + h1;
double i4;
i4 = y2 + h2;

/*double c2;
c2 = e / 10;
double c22;
c22 = c2 % 10;
double c222 = Math.Round(c22, 0);
double c3;
c3 = e % 10;
double c333 = Math.Round(c3, 0);

double t1;
t1 = r / 100;
double t111 = Math.Round(t1, 0);
double t2;
t2 = r / 10;
double t22;
t22 = t2 % 10;
double t222 = Math.Round(t22, 0);
double t3;
t3 = r % 10;
double t333 = Math.Round(t3, 0);

double z1;
z1 = c111 + c222 + c333;
double z2;
z2 = t111 + t222 + t333;*/

if (x1 >= x2 & y1 >= y2 & i1 <= i2 & i3 <= i4)
{
    Console.WriteLine($"Все точки первого внутри второго.");
}
else if (i1 < x2 || i2 < x1 || i3 < y2 || i4 < y1)
{
    Console.WriteLine($"Прямоугольники не пересекаются.");
}
else
{
    Console.WriteLine($"Вы любите котов?");
}