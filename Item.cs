using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace FaresSadek_ScaryMazeCHICA
{
    public class Item : Entity
    {
        public string ImageFile;
        private ItemType type;
        public ItemType Type { get => type;  }

        public Item(int row, int col, ItemType type) : base(row, col)
        {
            Row = row;
            Col = col;
            this.type = type;
        }


        public override void Draw(Graphics g)
        {

        }
    }
}
