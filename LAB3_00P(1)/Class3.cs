using LAB3_OOP_1_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3_00P_1_
{
    public class DimensionValidator
    {
        public bool ValidateMatrix(Matrix m1, Matrix m2)
        {
            return m1.GetRowCount() == m2.GetRowCount() &&
                   m1.GetColumnCount() == m2.GetColumnCount();
        }

        public bool ValidateVector(Vector v1, Vector v2)
        {
            return v1.GetSize() == v2.GetSize();
        }
    }
}
