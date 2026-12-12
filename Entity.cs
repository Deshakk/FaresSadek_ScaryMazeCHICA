using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FaresSadek_ScaryMazeCHICA
{
    public abstract class Entity
    {
        private int row;
        private int col;

        public int Row { get => row; set => row = value; }
        public int Col { get => col; set => col = value; }

        public Entity(int row, int col) 
        {
            Row = row;
            Col = col;
        }
        public abstract void Draw(Graphics g);
    }
}
