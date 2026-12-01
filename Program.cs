// Лабораторна робота №5. Методи та параметри в C#: передача даних і організація коду.
Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------- 1. Метод без параметрів ----------
Hello();

// ---------- 2. Метод із параметрами ----------
GreetUser("Anna");
GreetUser("Bohdan");
GreetUser("Ira");

// ---------- 3. Метод, що повертає значення ----------
int product = Multiply(6, 7);
Console.WriteLine("Multiply(6, 7) = " + product);
Console.WriteLine("Add(5, 3) = " + Add(5, 3));

// ---------- 4. ref та out ----------
Square(9, out int squared);
Console.WriteLine("Square(9) через out = " + squared);

int counter = 10;
Increase(ref counter, 5);
Console.WriteLine("Після Increase(ref counter, 5): counter = " + counter);

int copy = 10;
IncreaseByValue(copy, 5);
Console.WriteLine("Після IncreaseByValue(copy, 5) (без ref): copy = " + copy + " — не змінилась");

// ---------- 5. Методи з умовами і циклами ----------
int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8 };
Console.WriteLine("SumEven({1..8}) = " + SumEven(numbers));

// ---------- 6. Додаткове: Min / Max / Average ----------
Console.WriteLine($"Min(8, 3, 5) = {Min3(8, 3, 5)}");
Console.WriteLine($"Max(8, 3, 5) = {Max3(8, 3, 5)}");
Console.WriteLine($"Average(8, 3, 5) = {Average3(8, 3, 5):F2}");

// ======================= Самостійна робота =======================
Console.WriteLine();
Console.WriteLine("=== Самостійна: IsPrime ===");
foreach (int v in new[] { 2, 9, 17, 25, 29 })
    Console.WriteLine($"{v} — {(IsPrime(v) ? "просте" : "не просте")}");

Console.WriteLine();
Console.WriteLine("=== Самостійна: найбільший елемент масиву ===");
int[] sample = { 14, 3, 27, 9, 41, 8 };
Console.WriteLine($"Масив {string.Join(", ", sample)}; найбільший = {MaxOfArray(sample)}");

Console.WriteLine();
Console.WriteLine("=== Самостійна: кількість голосних ===");
foreach (string text in new[] { "Programming", "Привіт, світе" })
    Console.WriteLine($"\"{text}\" — голосних: {CountVowels(text)}");

Console.WriteLine();
Console.WriteLine("=== Самостійна: таблиця множення ===");
PrintMultiplicationTable(7);

// ==================== Методи ====================

static void Hello()
{
    Console.WriteLine("Hello, World!");
}

static void GreetUser(string name)
{
    Console.WriteLine("Hello, " + name + "!");
}

static int Add(int a, int b)
{
    return a + b;
}

static int Multiply(int a, int b)
{
    return a * b;
}

static void Square(int value, out int result)
{
    result = value * value;
}

static void Increase(ref int target, int amount)
{
    target += amount;
}

static void IncreaseByValue(int target, int amount)
{
    target += amount; // змінюється лише локальна копія
}

static int SumEven(int[] numbers)
{
    int sum = 0;
    foreach (int n in numbers)
    {
        if (n % 2 == 0) sum += n;
    }
    return sum;
}

static int Min3(int a, int b, int c) => Math.Min(a, Math.Min(b, c));

static int Max3(int a, int b, int c) => Math.Max(a, Math.Max(b, c));

static double Average3(int a, int b, int c) => (a + b + c) / 3.0;

static bool IsPrime(int number)
{
    if (number < 2) return false;
    for (int i = 2; i * i <= number; i++)
        if (number % i == 0) return false;
    return true;
}

static int MaxOfArray(int[] array)
{
    int max = array[0];
    foreach (int v in array)
        if (v > max) max = v;
    return max;
}

static int CountVowels(string text)
{
    const string vowels = "aeiouyAEIOUYаеєиіїоуюяАЕЄИІЇОУЮЯ";
    int count = 0;
    foreach (char ch in text)
        if (vowels.IndexOf(ch) >= 0) count++;
    return count;
}

static void PrintMultiplicationTable(int number)
{
    for (int i = 1; i <= 10; i++)
        Console.WriteLine($"{number} x {i} = {number * i}");
}
