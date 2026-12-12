using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FaresSadek_ScaryMazeCHICA
{
    public class Ghost : Entity
    {
        private bool visible = true; //AI FIX from line 95 in Player.cs
        public bool Visible { get => visible; set => visible = value; } //AI FIX from line 95 in Player.cs


        public Ghost(int row, int col) : base(row, col)
        {
            Row = row;
            Col = col;
        }

        
        public void Hide()
        {
            visible = false; //AI FIX from line 95 in Player.cs
        }
        public void Show()
        {
            visible = true; //AI FIX from line 95 in Player.cs
        }
        public override void Draw(Graphics g)
        {
            //TODO
        }
    }
}
