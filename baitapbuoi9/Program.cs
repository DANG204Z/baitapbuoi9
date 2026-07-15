using System;
using System.Collections.Generic;

class BauCuaGame
{
    static void Main()
    {
        int balance = 1000;
        int totalGames = 0, winGames = 0, loseGames = 0, maxWin = 0;

        string[] animals = { "Bầu", "Cua", "Tôm", "Cá", "Gà", "Nai" };
        Random rand = new Random();

        while (balance > 0)
        {
            Console.WriteLine($"\nSố dư hiện tại: {balance} điểm");
            Console.WriteLine("Danh sách linh vật:");
            for (int i = 0; i < animals.Length; i++)
                Console.WriteLine($"{i} - {animals[i]}");

            // Cho phép đặt nhiều linh vật
            Dictionary<int, int> bets = new Dictionary<int, int>();
            Console.WriteLine("Nhập cược (ví dụ: 0 100 để cược 100 điểm vào Bầu). Nhập 'x' để dừng:");
            while (true)
            {
                string input = Console.ReadLine();
                if (input.ToLower() == "x") break;

                string[] parts = input.Split(' ');
                if (parts.Length != 2) continue;

                int choice = int.Parse(parts[0]);
                int bet = int.Parse(parts[1]);

                if (bet > balance)
                {
                    Console.WriteLine("Không được cược vượt quá số dư!");
                    continue;
                }

                balance -= bet;
                if (bets.ContainsKey(choice))
                    bets[choice] += bet;
                else
                    bets[choice] = bet;
            }

            // Tung 3 xúc xắc
            int[] dice = new int[3];
            for (int i = 0; i < 3; i++)
                dice[i] = rand.Next(0, animals.Length);

            Console.WriteLine("Kết quả tung xúc xắc:");
            foreach (int d in dice)
                Console.Write(animals[d] + " ");
            Console.WriteLine();

            // Tính thắng thua
            int roundWin = 0;
            foreach (var bet in bets)
            {
                int countWin = 0;
                foreach (int d in dice)
                    if (d == bet.Key) countWin++;

                if (countWin > 0)
                {
                    int winAmount = bet.Value * countWin;
                    balance += bet.Value + winAmount; // trả lại tiền cược + tiền thắng
                    roundWin += winAmount;
                }
            }

            totalGames++;
            if (roundWin > 0)
            {
                winGames++;
                if (roundWin > maxWin) maxWin = roundWin;
                Console.WriteLine($"Bạn thắng {roundWin} điểm!");
            }
            else
            {
                loseGames++;
                Console.WriteLine("Bạn thua toàn bộ cược!");
            }

            Console.WriteLine("Tiếp tục chơi? (y/n)");
            string cont = Console.ReadLine();
            if (cont.ToLower() != "y") break;
        }

        Console.WriteLine("\n--- Thống kê ---");
        Console.WriteLine($"Tổng số ván: {totalGames}");
        Console.WriteLine($"Số ván thắng: {winGames}");
        Console.WriteLine($"Số ván thua: {loseGames}");
        Console.WriteLine($"Tiền thắng lớn nhất: {maxWin}");
        Console.WriteLine($"Số dư cuối cùng: {balance}");
    }
}
