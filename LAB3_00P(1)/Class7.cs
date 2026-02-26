using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3_00P_1_
{
    using System.Collections.Generic;

    public class VectorRepository
    {
        private List<Vector> vectors = new List<Vector>();

        public void AddVector(Vector vector)
        {
            vectors.Add(vector);
        }

        public Vector GetVector(int index)
        {
            return vectors[index];
        }
    }
}
