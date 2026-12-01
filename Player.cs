using System.Drawing;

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

        public Player(int row, int column) : base(row, column)
        {
            energy = 100;
            energy_max = 100;
            diamonds = 0;
            lives = 3;
            use_diamonds = false;
            current_Direction = Direction.NONE;
            state = NormalState.Instance;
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
            if (entity is Item item && item.Type == ItemType.Door)
            {
                if (diamonds > 0 && use_diamonds)
                {
                    diamonds--;
                    Maze.RemoveEntity(entity.Row, entity.Column);
                }
            }
        }

        public override void Draw(Graphics g)
        {
            // TODO
        }
    }
}