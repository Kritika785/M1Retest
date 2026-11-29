using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M1Practicee
{
    public class ArrayPrcatice11
    {
        public int[] AnalayzePerformance(int[,] grid, int rows, int cols)
        {

            int count = 0;
            int totalperformanceScore = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int sum = 0;
                    if (grid[i, j] % 2 == 0)
                    {
                        if (i - 1 >= 0 && j >= 0)
                        {
                            sum = sum + grid[i - 1, j];
                        }
                        if (i >= 0 && j - 1 >= 0)
                        {
                            sum = sum + grid[i, j - 1];
                        }
                        if (i >= 0 && j + 1 < cols)
                        {
                            sum = sum + grid[i, j + 1];
                        }
                        if (i + 1 < rows && j >= 0)
                        {
                            sum = sum + grid[i + 1, j];
                        }
                        if (sum > grid[i, j])
                        {
                            count++;
                            totalperformanceScore = totalperformanceScore + grid[i, j];

                        }
                    }
                }


            }
            return new int[] { count, totalperformanceScore };


        }
        public static void Main(string[] args)
        {
            int[,] grid =
            {
                {4,2,6 },
                { 8,10,3},
                {5,12,7 }
            };

            int rows = 3;
            int cols = 3;
            if (rows < 2 || cols < 2)
            {
                Console.WriteLine("Invalid Input");
            }
            ArrayPrcatice11 obj = new ArrayPrcatice11();

            int[] result = obj.AnalayzePerformance(grid, rows, cols);

            Console.WriteLine("Qualifying Elements: " + result[0]);
            Console.WriteLine("Total Performance Score: " + result[1]);

        }
    }


}

