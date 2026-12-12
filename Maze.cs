using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace FaresSadek_ScaryMazeCHICA
{
    public sealed class Maze //AI Prompt: What should be in the Maze class without coding them
    {
        private readonly string[] layout =
        { //AI prompt: Create a random layout
            // # = Wall | D = Door | A = Apple | $ = Diamond
            // G = Ghost | X = Award | C = CHICA (player) | . = empty
            "############",
            "#C...#...$.#",
            "#.##.#.###.#",
            "#..A...G...#",
            "###.####.#.#",
            "#$..G..#...#",
            "#.####.##D##",
            "#...A.G#..X#",
            "############"
        };

        public Entity[,] Entity_Data { get; }
        public Player Player { get; private set; } = null!;
        public int Rows => layout.Length;
        public int Columns => layout[0].Length;
        public bool IsFinished { get; private set; }

        public Maze()
        {
            Entity_Data = new Entity[Rows,Columns];
            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Columns; col++)
                {// # = Wall | D = Door | A = Apple | $ = Diamond
                 // G = Ghost | X = Award | C = CHICA (player) | . = empty
                    Entity entity = null;
                    switch (layout[row][col])
                    {
                        case '#':
                            entity = new Item(row, col, ItemType.Wall);
                            break;
                        case 'D':
                            entity = new Item(row, col, ItemType.Door);
                            break;
                        case 'A':
                            entity = new Item(row, col, ItemType.Apple);
                            break;
                        case '$':
                            entity = new Item(row, col, ItemType.Diamond);
                            break;
                        case 'G':
                            entity = new Ghost(row, col);
                            break;
                        case 'X':
                            entity = new Item(row, col, ItemType.Award);
                            break;
                    }
                    if((entity != null)) Entity_Data[row, col] = entity;
                    if (layout[row][col] == 'C') Player = new Player(row, col);
                }
            }
            if (Player == null) throw new InvalidOperationException("The map must have Chica.");
            Player.Maze = this;
        }

        public void RemoveEntity(int row, int column)
        {
            Entity_Data[row, column] = null;
        }

        public void GameOver()
        {
            IsFinished = true;
            MessageBox.Show("You Lost!");
        }

        public void Draw(Graphics g)
        {
            foreach (Entity entity in Entity_Data)
            {
                entity.Draw(g);
            }

            Player.Draw(g);
        }
    }
}
