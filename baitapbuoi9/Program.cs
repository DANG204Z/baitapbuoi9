// Bài 1
void SayHello() {
    Console.WriteLine("Xin chào C#");
}

// Bài 2
void PrintNumber(int n) {
    Console.WriteLine(n);
}

// Bài 3
int Sum(int a, int b) {
    return a + b;
}

// Bài 4
int Multiply(int a, int b) {
    return a * b;
}

// Bài 5
int Max(int a, int b) {
    return (a > b) ? a : b;
}

// Bài 6
bool IsEven(int n) {
    return n % 2 == 0;
}

// Bài 7
int Square(int n) {
    return n * n;
}

// Bài 8
double Perimeter(double length, double width) {
    return 2 * (length + width);
}

// Bài 9
double Area(double length, double width) {
    return length * width;
}

// Bài 10
double CelsiusToFahrenheit(double c) {
    return c * 9 / 5 + 32;
}
// Bài 11
bool IsPrime(int n) {
    if (n < 2) return false;
    for (int i = 2; i <= Math.Sqrt(n); i++) {
        if (n % i == 0) return false;
    }
    return true;
}

// Bài 12
int SumToN(int n) {
    int sum = 0;
    for (int i = 1; i <= n; i++) sum += i;
    return sum;
}

// Bài 13
int Factorial(int n) {
    int result = 1;
    for (int i = 1; i <= n; i++) result *= i;
    return result;
}

// Bài 14
int CountDigits(int n) {
    return n.ToString().Length;
}

// Bài 15
int SumDigits(int n) {
    int sum = 0;
    while (n > 0) {
        sum += n % 10;
        n /= 10;
    }
    return sum;
}

// Bài 16
int ReverseNumber(int n) {
    int rev = 0;
    while (n > 0) {
        rev = rev * 10 + n % 10;
        n /= 10;
    }
    return rev;
}

// Bài 17
bool IsPalindromeNumber(int n) {
    return n == ReverseNumber(n);
}

// Bài 18
int GCD(int a, int b) {
    while (b != 0) {
        int temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

// Bài 19
int LCM(int a, int b) {
    return (a * b) / GCD(a, b);
}

// Bài 20
void PrintMultiplicationTable(int n) {
    for (int i = 1; i <= 10; i++) {
        Console.WriteLine($"{n} x {i} = {n * i}");
    }
}
// Bài 21
int SumArray(int[] arr) {
    int sum = 0;
    foreach (int x in arr) sum += x;
    return sum;
}

// Bài 22
int FindMax(int[] arr) {
    return arr.Max();
}

// Bài 23
int CountEven(int[] arr) {
    return arr.Count(x => x % 2 == 0);
}

// Bài 24
int FindIndex(int[] arr, int x) {
    for (int i = 0; i < arr.Length; i++) {
        if (arr[i] == x) return i;
    }
    return -1;
}

// Bài 25
bool IsAscending(int[] arr) {
    for (int i = 1; i < arr.Length; i++) {
        if (arr[i] < arr[i - 1]) return false;
    }
    return true;
}
// Bài 26
void Swap(ref int a, ref int b) {
    int temp = a;
    a = b;
    b = temp;
}

// Bài 27
void Divide(int a, int b, out int quotient, out int remainder) {
    quotient = a / b;
    remainder = a % b;
}

// Bài 28 - Overloading
int Sum(int a, int b) => a + b;
double Sum(double a, double b) => a + b;
int Sum(int a, int b, int c) => a + b + c;

// Bài 29 - Fibonacci đệ quy
int Fibonacci(int n) {
    if (n == 0) return 0;
    if (n == 1) return 1;
    return Fibonacci(n - 1) + Fibonacci(n - 2);
}

// Bài 30 - Quản lý điểm sinh viên
double CalculateAverage(double[] scores) {
    return scores.Average();
}

double FindHighestScore(double[] scores) {
    return scores.Max();
}

double FindLowestScore(double[] scores) {
    return scores.Min();
}

int CountPassedStudents(double[] scores) {
    return scores.Count(s => s >= 5);
}
