//ex. 1
using static System.Console;

Write("Enter the number:");
int x = int.Parse(ReadLine());
add10(ref x);
WriteLine(x);
void add10(ref int x)
{
    if (x < 100)
    {
        x += 10;
    }
}

// ex. 2

Write("Enter the number:");
int y = int.Parse(ReadLine());
isEvenAdd1(ref y);
WriteLine(y);
void isEvenAdd1(ref int y)
{
    if (y % 2 == 0)
    {
        y += 1;
    }
}

//ex. 3

Write("Enter the number1:");
int n = int.Parse(ReadLine());
Write("Enter the number2:");

int m = int.Parse(ReadLine());
makeMax0(ref n, ref m);
WriteLine($"After: {n}, {m}");
void makeMax0(ref int n, ref int m)
{
    if (n > m)
    {
        n = 0;
    }
    else
    {
        m = 0;
    }
}

//ex. 4


Write("Enter the number:");
int number = int.Parse(ReadLine());
Write("Enter  max:");

int max = int.Parse(ReadLine());
maxLimit(ref number, ref max);
WriteLine($"After: {number}, {max}");
void maxLimit(ref int number, ref int max)
{
    if (number > max)
    {
        number = max;
    }
    else
    {
        m = 0;
    }
}

// ex. 5

Write("Enter the number1:");
int a = int.Parse(ReadLine());
Write("Enter the number2:");
int b = int.Parse(ReadLine());
plus5(ref a, ref b);
WriteLine($"After: {a}, {b}");
void plus5(ref int a, ref int b)
{
    if (a < b)
    {
        a += 5;
    }
    else
    {
        b += 5;
    }
}

// ex.6

Write("Enter the number:");
int num = int.Parse(ReadLine());
make0(ref num);
WriteLine(num);
void make0(ref int num)
{
    if (num < 0)
    {
        num = 0;
    }
}

// ex. 7

Write("Enter the number1:");
int num1 = int.Parse(ReadLine());
Write("Enter the number2:");
int num2 = int.Parse(ReadLine());
reduceNum(ref num1, ref num2);
WriteLine($"After: {num1}, {num2}");
void reduceNum(ref int num1, ref int num2)
{
    if (num1 > num2)
    {
        num1 -= 10;
    }
    else
    {
        num2 -= 10;
    }
}



