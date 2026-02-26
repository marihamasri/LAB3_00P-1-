using LAB3_00P_1_;
using LAB3_OOP_1_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3_OOP
{
    public class MatrixCalculator
    {
        private DimensionValidator validator;

        public MatrixCalculator()
        {
            validator = new DimensionValidator();
        }

        public Matrix Add(Matrix m1, Matrix m2)
        {
            if (!validator.ValidateMatrix(m1, m2))
                return null;

            Matrix result = new Matrix(m1.GetRowCount(), m1.GetColumnCount());

            for (int i = 0; i < m1.GetRowCount(); i++)
            {
                for (int j = 0; j < m1.GetColumnCount(); j++)
                {
                    double sum = m1.GetRow(i).GetValue(j) +
                                 m2.GetRow(i).GetValue(j);

                    result.GetRow(i).SetValue(j, sum);
                }
            }

            return result;
        }
    }
}
