// Bài 1: Nhập số phần tử n và mảng
        Console.Write("Nhap n = ");
        int n = int.Parse(Console.ReadLine());
        int[] a = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"a[{i}] = ");
            a[i] = int.Parse(Console.ReadLine());
        }

        // Xuất mảng
        Console.Write("Mang: ");
        for (int i = 0; i < n; i++) Console.Write(a[i] + " ");
        Console.WriteLine();

        // Bài 2 & 3: Tính Tổng và Trung bình cộng
        int tong = 0;
        int demChan = 0;
        for (int i = 0; i < n; i++)
        {
            tong += a[i];
            if (a[i] % 2 == 0) demChan++; // Bài 4: Đếm số chẵn
        }
        double tbc = (double)tong / n;
        Console.WriteLine($"Tong = {tong}");
        Console.WriteLine($"TBC = {tbc}");
        Console.WriteLine($"So luong so chan = {demChan}");

        // Bài 5, 6 & 7: Tìm Max, Min và vị trí của Max
        int max = a[0];
        int viTriMax = 0;
        int min = a[0];

        for (int i = 1; i < n; i++)
        {
            if (a[i] > max)
            {
                max = a[i];
                viTriMax = i; // Vị trí đầu tiên xuất hiện Max
            }
            if (a[i] < min)
            {
                min = a[i];
            }
        }
        Console.WriteLine($"Max = {max} tai vi tri {viTriMax}");
        Console.WriteLine($"Min = {min}");
    }
}
bool laTangDan = true;
for (int i = 0; i < n - 1; i++)
{
    if (a[i] > a[i + 1])
    {
        laTangDan = false;
        break; // Chỉ cần 1 cặp vi phạm là kết luận ngay
    }
}
Console.WriteLine(laTangDan ? "Tang dan" : "Khong tang dan");
// Hàm bổ trợ kiểm tra số nguyên tố
static bool KiemTraSNT(int n)
{
    if (n < 2) return false;
    for (int i = 2; i <= Math.Sqrt(n); i++)
        if (n % i == 0) return false;
    return true;
}

// Trong hàm Main:
Console.Write("Cac so nguyen to: ");
int demSNT = 0;
for (int i = 0; i < n; i++)
{
    if (KiemTraSNT(a[i]))
    {
        Console.Write(a[i] + " ");
        demSNT++;
    }
}
int max1 = int.MinValue;
int max2 = int.MinValue;

for (int i = 0; i < n; i++)
{
    if (a[i] > max1)
    {
        max2 = max1; // Cập nhật số lớn thứ hai cũ
        max1 = a[i]; // Cập nhật số lớn nhất mới
    }
    else if (a[i] > max2 && a[i] != max1)
    {
        max2 = a[i];
    }
}
Console.WriteLine($"So lon thu hai = {max2}");
for (int i = 0; i < n - 1; i++)
{
    for (int j = 0; j < n - i - 1; j++)
    {
        if (a[j] > a[j + 1])
        {
            // Hoán vị hai phần tử
            int temp = a[j];
            a[j] = a[j + 1];
            a[j + 1] = temp;
        }
    }
}
// Cách đơn giản nhất: Đếm số lượng số dương để tạo mảng mới
int demDuong = 0;
for (int i = 0; i < n; i++) if (a[i] >= 0) demDuong++;

int[] mangMoi = new int[demDuong];
int index = 0;
for (int i = 0; i < n; i++)
{
    if (a[i] >= 0)
    {
        mangMoi[index] = a[i];
        index++;
    }
}
using System;

class Program
{
    static void Main()
    {
        int[] a = null;
        int n = 0;

        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Nhap mang");
            Console.WriteLine("2. Xuat mang");
            Console.WriteLine("3. Tong cac phan tu");
            Console.WriteLine("4. Tim Max");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon chuc nang: ");
            
            int chon = int.Parse(Console.ReadLine());
            if (chon == 0) break;

            switch (chon)
            {
                case 1:
                    Console.Write("Nhap n = ");
                    n = int.Parse(Console.ReadLine());
                    a = new int[n];
                    for (int i = 0; i < n; i++) {
                        Console.Write($"a[{i}] = ");
                        a[i] = int.Parse(Console.ReadLine());
                    }
                    break;
                case 2:
                    if (a == null) { Console.WriteLine("Hay nhap mang truoc!"); break; }
                    Console.Write("Mang: ");
                    foreach (int x in a) Console.Write(x + " ");
                    Console.WriteLine();
                    break;
                case 3:
                    // Tính tổng...
                    break;
                case 4:
                    // Tìm max...
                    break;
                default:
                    Console.WriteLine("Chon sai, hay chon lai!");
                    break;
            }
        }
    }
}