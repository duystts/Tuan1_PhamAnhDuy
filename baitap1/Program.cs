using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitap1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Random rand = new Random();
            string target = rand.Next(100, 1000).ToString();
            int attempts = 0;
            const int maxAttempts = 7;

            Console.WriteLine("Chào mừng đến với trò chơi đoán số!");
            Console.WriteLine("Hãy đoán số có 3 chữ số từ 100 đến 999.");
            Console.WriteLine("Bạn có tối đa 7 lần đoán.");
            Console.WriteLine("+: đúng số và đúng vị trí");
            Console.WriteLine("?: đúng số nhưng sai vị trí\n");

            while (attempts < maxAttempts)
            {
                Console.Write($"Lần đoán {attempts + 1}: ");
                string guess = Console.ReadLine();

                if (guess.Length != 3 || !int.TryParse(guess, out int num) || num < 100)
                {
                    Console.WriteLine("Vui lòng nhập số có 3 chữ số từ 100 đến 999!");
                    continue;
                }

                attempts++;
                string feedback = GetFeedback(target, guess);
                Console.WriteLine($"Kết quả: {feedback}");

                if (feedback == "+++")
                {
                    Console.WriteLine($"\nChúc mừng! Bạn đã đoán đúng số {target} sau {attempts} lần đoán!");
                    Console.WriteLine("Nhấn phím bất kỳ để thoát...");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine();
            }

            Console.WriteLine($"\nBạn đã hết lượt đoán! Số đúng là: {target}");
            Console.WriteLine("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }

        static string GetFeedback(string target, string guess)
        {
            char[] feedback = new char[3];
            bool[] targetUsed = new bool[3];
            bool[] guessUsed = new bool[3];

            for (int i = 0; i < 3; i++)
            {
                if (target[i] == guess[i])
                {
                    feedback[i] = '+';
                    targetUsed[i] = true;
                    guessUsed[i] = true;
                }
            }

            for (int i = 0; i < 3; i++)
            {
                if (!guessUsed[i])
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (!targetUsed[j] && target[j] == guess[i])
                        {
                            feedback[i] = '?';
                            targetUsed[j] = true;
                            break;
                        }
                    }
                }
            }

            return new string(feedback).Replace('\0', ' ').TrimEnd();
        }
    }
}
