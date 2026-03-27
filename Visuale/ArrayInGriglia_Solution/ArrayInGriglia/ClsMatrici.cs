using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArrayInGriglia
{
    internal class ClsMatrici
    {
        internal static void CaricaMatriceRandom(int[,] m)
        {
            Random rnd = new Random();
            for (int i = 0; i < m.GetLength(0); i++)
                for (int j = 0; j < m.GetLength(1); j++)
                    m[i, j] = rnd.Next(1, 100);
        }

        internal static void VisualizzaMatrice(int[,] m, DataGridView dgv)
        {
            for (int i = 0; i < m.GetLength(0); i++)
                for (int j = 0; j < m.GetLength(1); j++)
                    dgv.Rows[i].Cells[j].Value = m[i,j].ToString();
        }
    }
}
