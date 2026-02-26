using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3_00P_1_
{
    using LAB3_OOP;
    using LAB3_OOP_1_;
    using System;

    class Program
    {
        static void Main(string[] args)
        {
            InputHandler input = new InputHandler();
            MatrixCalculator matrixCalc = new MatrixCalculator();
            VectorCalculator vectorCalc = new VectorCalculator();

            Console.WriteLine("Matrix 1:");
            Matrix m1 = input.CreateMatrix();

            Console.WriteLine("Matrix 2:");
            Matrix m2 = input.CreateMatrix();

            Matrix matrixResult = matrixCalc.Add(m1, m2);

            Console.WriteLine("Matrix Addition Result:");
            for (int i = 0; i < matrixResult.GetRowCount(); i++)
            {
                for (int j = 0; j < matrixResult.GetColumnCount(); j++)
                {
                    Console.Write(matrixResult.GetRow(i).GetValue(j) + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nVector 1:");
            Vector v1 = input.CreateVector();

            Console.WriteLine("Vector 2:");
            Vector v2 = input.CreateVector();

            Vector vectorResult = vectorCalc.Add(v1, v2);

            Console.WriteLine("Vector Addition Result:");
            for (int i = 0; i < vectorResult.GetSize(); i++)
            {
                Console.Write(vectorResult.GetValue(i) + " ");
            }
        }
    }
}
