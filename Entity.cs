using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FaresSadek_ScaryMazeCHICA
{
    public abstract class Entity
    {
        private int row;
        private int column;

        public int Row { get => row; set => row = value; }
        public int Column { get => column; set => column = value; }

        public Entity(int row, int column) { }
        public abstract void Draw(Graphics g);
    }
}
