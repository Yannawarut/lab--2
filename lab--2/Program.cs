using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab__2
{
    internal class Program
    {   
        // นายญาณวรุฒม์ บัวอินทร์ 683450054-3
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            int[] inputNumber = new int[100];
            int i = 0;
            Console.WriteLine("กรุณาป้อนหมายเลข (พิมพ์ q หรือ Q จบการทำงาน)): ");
            while (true)
            {
                //get user input
                string inputA = Console.ReadLine();
                if (inputA == "q" || inputA == "Q")
                {
                    break;
                }
                // แปลงค่าจาก string เป็น int
                int a = int.Parse(inputA);
                //add to array
                inputNumber[i] = a;
                i++;
            }
            double mean = Mean(inputNumber, i + 1);

            if (i > 0)
            {
                int[] actualData = new int[i];
                Array.Copy(inputNumber, actualData, i);

                //  หาค่าเฉลี่ย
                double average = CalculateMean(actualData);

                //  หาค่าสูงสุด/ต่ำสุด
                int max = actualData.Max();
                int min = actualData.Min();

                //  หาค่ากลาง (Median)
                double median = CalculateMedian(actualData);

                //  เรียงลำดับ
                int[] asc = actualData.OrderBy(x => x).ToArray();
                int[] desc = actualData.OrderByDescending(x => x).ToArray();

                // แสดงผล
                Console.WriteLine("\n--- ผลการคำนวณ ---");
                Console.WriteLine($"ค่าเฉลี่ย (Mean): {average:F4}");
                Console.WriteLine($"ค่าสูงสุด (Max): {max}");
                Console.WriteLine($"ค่าต่ำสุด (Min): {min}");
                Console.WriteLine($"ค่ากลาง (Median): {median}");
                Console.WriteLine($"เรียงจากน้อยไปมาก: {string.Join(", ", asc)}");
                Console.WriteLine($"เรียงจากมากไปน้อย: {string.Join(", ", desc)}");
            }

        }
        static double Mean(int[] inputArray, int n)
        {
            return 0.00;
        }
        static double CalculateMean(int[] data)
        {
            return data.Average();
        }
        static double CalculateMedian(int[] data)
        {
            int[] sortedData = data.OrderBy(x => x).ToArray();
            int size = sortedData.Length;
            int mid = size / 2;

            return (size % 2 != 0)
                ? (double)sortedData[mid]
                : (double)(sortedData[mid - 1] + sortedData[mid]) / 2;
        }
    }   
}
