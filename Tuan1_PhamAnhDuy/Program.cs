using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Tuan1_PhamAnhDuy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("--- BÀI 0.1 ---");
            Console.Write("Nhap so a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Nhap so b: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("Nhap so c: ");
            int c = int.Parse(Console.ReadLine());

            int tong3 = a + b + c;
            int max3 = a;
            if (b > max3) max3 = b;
            if (c > max3) max3 = c;
            double tbc3 = (double)tong3 / 3;

            Console.WriteLine("Tong: " + tong3);
            Console.WriteLine("So lon nhat: " + max3);
            Console.WriteLine("TBC: " + tbc3);

            Console.WriteLine("\n--- BÀI 0.2 ---");
            Console.Write("Nhap so luong n: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap so thu " + (i + 1) + ": ");
                arr[i] = int.Parse(Console.ReadLine());
            }

            long tongArr = 0;
            int maxArr = arr[0];
            int minArr = arr[0];

            for (int i = 0; i < n; i++)
            {
                tongArr += arr[i];
                if (arr[i] > maxArr) maxArr = arr[i];
                if (arr[i] < minArr) minArr = arr[i];
            }

            double tbcArr = (double)tongArr / n;
            Array.Sort(arr);

            Console.WriteLine("Tong: " + tongArr);
            Console.WriteLine("Lon nhat: " + maxArr);
            Console.WriteLine("Nho nhat: " + minArr);
            Console.WriteLine("TBC: " + tbcArr);
            Console.Write("Sap xep tang dan: ");
            foreach (int x in arr)
            {
                Console.Write(x + " ");
            }

            Console.ReadKey();
        }
    }
}
