int x = 5;
DoubleValue(ref x);
Console.WriteLine(x);

int a = 3;
int b = 8;
Console.WriteLine($"До Swap: a = {a}, b = {b}");
Swap(ref a, ref b);
Console.WriteLine($"После Swap: a = {a}, b = {b}");

if (TryDivide(10, 2, out int quotient))
{
    Console.WriteLine($"10 / 2 = {quotient}");
}
else
{
    Console.WriteLine("Деление на ноль невозможно");
}

if (TryDivide(10, 0, out int zeroQuotient))
{
    Console.WriteLine($"10 / 0 = {zeroQuotient}");
}
else
{
    Console.WriteLine($"Деление на ноль невозможно ({zeroQuotient})");
}

DivideWithRemainder(17, 5, out int divPart, out int remPart);
Console.WriteLine($"17 / 5 = {divPart}, остаток = {remPart}");

CharacterStats stats = new CharacterStats
{
    Health = 100,
    Damage = 25,
    Armor = 10
};
PrintStats(in stats);

Console.WriteLine(FormatHero("Арагорн", 15));
Console.WriteLine(FormatHero("Леголас", 20, showStats: false));
Console.WriteLine(FormatHero("Гэндальф", showStats: true, heroClass: "Маг", level: 50));

void DoubleValue(ref int number)
{
    number = number * 2;
}

void Swap(ref int first, ref int second)
{
    int temp = first;
    first = second;
    second = temp;
}

bool TryDivide(int dividend, int divisor, out int result)
{
    if (divisor == 0)
    {
        result = 0;
        return false;
    }

    result = dividend / divisor;
    return true;
}

void DivideWithRemainder(int dividend, int divisor, out int quotientResult, out int remainderResult)
{
    if (divisor == 0)
    {
        quotientResult = 0;
        remainderResult = 0;
        return;
    }

    quotientResult = dividend / divisor;
    remainderResult = dividend % divisor;
}

void PrintStats(in CharacterStats value)
{
    Console.WriteLine($"HP: {value.Health}");
    Console.WriteLine($"Урон: {value.Damage}");
    Console.WriteLine($"Броня: {value.Armor}");
}

string FormatHero(string name, int level, string heroClass = "Воин", bool showStats = true)
{
    if (!showStats)
    {
        return $"{name} (ур. {level})";
    }

    return $"{name}, ур. {level}, класс: {heroClass}";
}

struct CharacterStats
{
    public int Health;
    public int Damage;
    public int Armor;
}