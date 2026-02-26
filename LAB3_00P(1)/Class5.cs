using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB3_00P_1_
{
    public class VectorCalculator
    {
        private DimensionValidator validator;

        public VectorCalculator()
        {
            validator = new DimensionValidator();
        }

        public Vector Add(Vector v1, Vector v2)
        {
            if (!validator.ValidateVector(v1, v2))
                return null;

            Vector result = new Vector(v1.GetSize());

            for (int i = 0; i < v1.GetSize(); i++)
            {
                double sum = v1.GetValue(i) + v2.GetValue(i);
                result.SetValue(i, sum);
            }

            return result;
        }
    }
}
