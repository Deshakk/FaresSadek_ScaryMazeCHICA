using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FaresSadek_ScaryMazeCHICA
{
    public class Player : Entity
    {
        private int energy;
        private int energy_max;
        private int diamonds;
        private int lives;
        private bool use_diamonds;
        private Direction current_Direction;
        private IState state;

        public int Energy { get => energy; set => energy = value; }
        public int Energy_Max { get => energy_max; set => energy_max = value; }
        public int Diamonds { get => diamonds; set => diamonds = value; }
        public int Lives { get => lives; set => lives = value; }
        public bool Use_Diamonds { get => use_diamonds; set => use_diamonds = value; }
        public Direction Current_Direction { get => current_Direction; set => current_Direction = value; }
        public IState State { get => state; set => state = value; }

        public Maze Maze { get; set; }

        public Player(int row, int col) : base(row, col)
        {
            energy = 100;
            energy_max = 100;
            diamonds = 0;
            lives = 3;
            use_diamonds = false;
            current_Direction = Direction.NONE;
            state = Normal_State.Instance;
        }

        public void Heal()
        {
            energy = energy_max;
        }

        public void Lose_Life()
        {
            lives--;
            if (lives <= 0)
            {
                Maze.GameOver();
            }
            else Heal();
        }

        public void Lose_Energy(int damage)
        {
            energy -= damage;
            if (energy <= 0)
            {
                Lose_Life();
            }
                
        }

        public void Open_Door(Entity entity)
        {
            // AI Help (Line 68): How do i create the following if statement for a public void method from this UML diagram:
            // if the entity is an instance of the Item class and its type is Door
            if (entity is Item item && item.Type == ItemType.Door) 
            {
                if (diamonds > 0 && use_diamonds)
                {
                    diamonds--;
                    Maze.RemoveEntity(entity.Row, entity.Col);
                }
            }
        }
        //AI Prompt: help me fill out the methods for question 2.
        //Let me fill the code myself, only help
        public void Move()
        {
            // 1- get the velocity and calculate next_Row and next_Column
            Point velocity = Get_Velocity();
            int next_Col = velocity.X;
            int next_Row = velocity.Y;
            // 2- if the next box is outside the maze -> stop
            if (!Check_Maze_Bounds(next_Row, next_Col)) return;
            // 3- get the entity in the next box
            Entity entity = Maze.Entity_Data[next_Row,next_Col];
            // 4- if I can't pass through it -> stop
            if(!Can_Pass_Through(entity)) return;
            // 5- if it's a visible ghost -> Hit_Ghost and stop
            if (entity is Ghost ghost && ghost.Visible) //AI Prompt: I have an error in line 95 *fix in ghost.cs*
            {
                state.Hit_Ghost(this);
                return;
            }
            // 6- lose 5 energy
            Lose_Energy(5);
            // 7- move: update Row and Col
            Row = next_Row;
            Col = next_Col;
            // 8- apple or diamond -> call the state's method and remove it
            if (entity is Item item && item.Type == ItemType.Apple)
            {
                state.Eat_Apple(this);
                Maze.RemoveEntity(next_Row, next_Col);
            }
            if (entity is Item item2 && item2.Type == ItemType.Diamond)
            {
                state.Take_Diamond(this);
                Maze.RemoveEntity(next_Row, next_Col);
            }
        }
        public Point Get_Velocity()
        {
            switch (current_Direction)
            {
                case Direction.UP:
                    return new Point(0, -1);
                case Direction.DOWN:
                    return new Point(0, +1);
                case Direction.LEFT:
                    return new Point(-1, 0);
                case Direction.RIGHT:
                    return new Point(+1, 0);
                default:
                    return new Point(0, 0);
            }
        }
        public bool Check_Maze_Bounds(int next_row, int next_column)
        {
            //checks the inside bounds of the maze
            return (next_row >= 0 && next_row < Maze.Rows &&
                next_column >= 0 && next_column < Maze.Columns);
                
        }
        public bool Can_Pass_Through(Entity entity)
        {
            //if block empty -> pass through
            if (entity == null) return true;
            //if block is wall -> can't pass
            if (entity is Item item && item.Type == ItemType.Wall) return false;
            //if block is door -> pass only if door is open
            if (entity is Item item2 && item2.Type == ItemType.Door)
            {
                Open_Door(entity);
                return Maze.Entity_Data[entity.Row, entity.Col] == null;
            }
            //if block is anything else -> pass through
            return true;
        }
        public override void Draw(Graphics g)
        {
            // TODO
        }
    }
}