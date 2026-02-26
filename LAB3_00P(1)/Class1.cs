using System;
using System.Collections.Generic;

namespace LAB3_OOP_1_
{
    public class Matrix
    {
        private List<Row> rows;

        public Matrix(int rowCount, int colCount)
        {
            rows = new List<Row>();

            for (int i = 0; i < rowCount; i++)
            {
                rows.Add(new Row(colCount));
            }
        }

        public Row GetRow(int index)
        {
            return rows[index];
        }

        public int GetRowCount()
        {
            return rows.Count;
        }

        public int GetColumnCount()
        {
            return rows[0].GetSize();
        }
    }
}