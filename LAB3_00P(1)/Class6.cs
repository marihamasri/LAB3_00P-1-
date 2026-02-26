using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3_00P_1_
{
    using LAB3_OOP_1_;
    using System.Collections.Generic;

    public class MatrixRepository
    {
        private List<Matrix> matrices = new List<Matrix>();

        public void AddMatrix(Matrix matrix)
        {
            matrices.Add(matrix);
        }

        public Matrix GetMatrix(int index)
        {
            return matrices[index];
        }
    }
}
