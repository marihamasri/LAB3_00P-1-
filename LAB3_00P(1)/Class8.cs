using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3_00P_1_
{
    using LAB3_OOP_1_;
    using System;

    public class InputHandler
    {
        public Matrix CreateMatrix()
        {
            Console.Write("Enter rows: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Enter columns: ");
            int cols = int.Parse(Console.ReadLine());

            Matrix matrix = new Matrix(rows, cols);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Value [{i},{j}]: ");
                    double value = double.Parse(Console.ReadLine());
                    matrix.GetRow(i).SetValue(j, value);
                }
            }

            return matrix;
        }

        public Vector CreateVector()
        {
            Console.Write("Enter vector size: ");
            int size = int.Parse(Console.ReadLine());

            Vector vector = new Vector(size);

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Value [{i}]: ");
                double value = double.Parse(Console.ReadLine());
                vector.SetValue(i, value);
            }

            return vector;
        }
    }
}
