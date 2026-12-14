using Leason2;

Console.WriteLine("Заполните длинну массива");

var Count = Convert.ToInt32(Console.ReadLine());

var array = new int[Count];
for (int elm = 0; elm < Convert.ToInt32(Count); elm++)
{
    Console.WriteLine($"Заполните число {elm} = ");
    array[elm] = Convert.ToInt32(Console.ReadLine());
}



HMath _clsmath = new HMath();

Console.WriteLine($" Факториал равен: {_clsmath.factorial(array[0])}");
Console.WriteLine($" Сумма равна: {_clsmath.Sum(array)}");
Console.WriteLine($" Максимальное число: {_clsmath.Max(array)}");
Console.WriteLine($" Минимальное число: {_clsmath.Min(array)}");
