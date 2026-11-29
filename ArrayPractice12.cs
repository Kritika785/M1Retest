using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M1Practicee
{
    public class ArrayPractice12
    {
        public int[] AnalyzeScores(int[,] scores, int rows, int cols)
        {
            int max = int.MinValue;

            for (int i = 0; i < rows; i++)
            {
                int rowSum = 0;
                for (int j = 0; j < cols; j++)
                {
                    rowSum = rowSum + scores[i, j];
                }
                Console.WriteLine($"Row sum {i}  :" + rowSum);

                if (rowSum > max)
                {
                    max = rowSum;

                }
            }

            int max1 = int.MinValue;
            for (int j = 0; j < cols; j++)
            {
                int columnSum = 0;
                for (int i = 0; i < rows; i++)
                {
                    columnSum = columnSum + scores[i, j];
                }
                Console.WriteLine($"Column Sum {j} :" + columnSum);


                if (columnSum > max1)
                {
                    max1 = columnSum;
                }



            }

            return new int[] { max, max1 };
        }
        public static void Main(string[] args)
        {
            ArrayPractice12 obj = new ArrayPractice12();
            int[,] scores =
            {
                {12,25,18,30 },
                {40,15,22,10 },
                {16,35,28,20 }
            };

            int rows = 3;
            int cols = 4;

            int[] result = obj.AnalyzeScores(scores, rows, cols);
            Console.WriteLine("Maximum Row Sum :" + result[0]);
            Console.WriteLine("Maximum Column Sum :" + result[1]);

        }
    }
}

