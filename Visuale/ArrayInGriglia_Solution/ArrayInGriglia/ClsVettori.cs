using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArrayInGriglia
{
    internal class ClsVettori
    {
        internal static void VisualizzqaVettore(string[] cognomi, DataGridView dgv)
        {
            for (int i = 0; i < cognomi.Length; i++) {
                dgv.Rows[i].Cells[0].Value = cognomi[i];
            }
        }
    }
}
