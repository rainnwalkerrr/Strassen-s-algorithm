using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrassenAlgorithm
{
    class Program
    {
        static int[,] Strassen(int[,] A, int[,] B)

        {
            int n = A.GetLength(0); int[,] C = new int[n, n];

            if (n == 2)
            {
                int colsA = A.GetLength(1); int colsB = B.GetLength(1);

                C = new int[n, colsB];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < colsB; j++)
                    {
                        for (int k = 0; k < colsA; k++)
                        {
                            C[i, j] += A[i, k] * B[k, j];

                        }
                    }
                }
            }
            else
            {

                int halfSize = n / 2;

                int[,] p1 = Strassen(AddMatrixWithLocation(A, 0, 0, halfSize, halfSize, halfSize),
                AddMatrixWithLocation(B, 0, 0,
                halfSize, halfSize, halfSize));
                int[,] p2 = Strassen(AddMatrixWithLocation(A, halfSize, 0, halfSize, halfSize, halfSize),
                AddMatrixWithLocation(B, 0, 0,
                0, 0, halfSize));
                int[,] p3 = Strassen(AddMatrixWithLocation(A, 0, 0,
                0, 0, halfSize),
                SubMatrixWithLocation(B, 0, halfSize, halfSize, halfSize, halfSize));

                int[,] p4 = Strassen(AddMatrixWithLocation(A, halfSize, halfSize, halfSize, halfSize, halfSize),
                SubMatrixWithLocation(B,
                halfSize, 0, 0, 0, halfSize));
                int[,] p5 = Strassen(AddMatrixWithLocation(A, 0, 0,
                0, halfSize, halfSize),
                AddMatrixWithLocation(B, halfSize, halfSize, halfSize, halfSize, halfSize));

                int[,] p6 = Strassen(SubMatrixWithLocation(A, halfSize, 0, 0, 0, halfSize),

                AddMatrixWithLocation(B, 0, 0,
                0, halfSize, halfSize));
                int[,] p7 = Strassen(SubMatrixWithLocation(A, 0, halfSize, halfSize, halfSize, halfSize),
                AddMatrixWithLocation(B, halfSize, 0, halfSize, halfSize, halfSize));



                for (int i = 0; i < halfSize; i++)
                {
                    for (int j = 0; j < halfSize; j++)
                    {

                        C[i, j] = p1[i, j] + p4[i, j] - p5[i, j] + p7[i, j];
                        C[i, j + halfSize] = p3[i, j] + p5[i, j];
                        C[i + halfSize, j] = p2[i, j] + p4[i, j]; C[i + halfSize, j + halfSize] = p1[i, j] + p3[i, j] - p2[i, j] + p6[i, j];
                    }
                }


            }

            return C;
        }
        static int[,] AddMatrixWithLocation(int[,] matrix, int aRow, int aCol, int bRow, int bCol, int n)
        {
            int[,] result = new int[n, n];
            if (aRow == aCol && aRow == bRow && aRow == bCol)
            {
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        result[i, j] = matrix[i + aRow, j + aCol];
                    }
                }
                return result;

            }
            else
            {

                for (int i = 0; i < n; i++)
                {

                    for (int j = 0; j < n; j++)
                    {
                        result[i, j] = matrix[i + aRow, j + aCol] + matrix[i + bRow, j + bCol];
                    }

                }
                return result;
            }

        }
        static int[,] SubMatrixWithLocation(int[,] matrix, int aRow, int aCol, int bRow, int bCol, int n)
        {
            int[,] result = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    result[i, j] = matrix[i + aRow, j + aCol] - matrix[i + bRow, j + bCol];
                }
            }
            return result;
        }
        static void Main()
        {
            Console.WriteLine("Введите значение n для (2^n):"); int n = Convert.ToInt32(Console.ReadLine());
            int size = (int)Math.Pow(2, n);
            Random rand = new Random(); int[,] A = new int[size, size]; int[,] B = new int[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    A[i, j] = rand.Next(1, 10);
                    B[i, j] = rand.Next(1, 10);
                }
            }
            Console.WriteLine("Матрица A:"); PrintMatrix(A);
            Console.WriteLine("Матрица B"); PrintMatrix(B);

            Console.WriteLine("Результат умножения матриц: "); PrintMatrix(Strassen(A, B));


            Stopwatch Sw = Stopwatch.StartNew(); Sw.Start();
            Strassen(A, B);

            Sw.Stop();



            Console.WriteLine("Время: " + Sw.ElapsedMilliseconds + "ms");
            

            Console.WriteLine();
        }
        static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }

}
