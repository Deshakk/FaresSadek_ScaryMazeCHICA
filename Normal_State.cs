using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FaresSadek_ScaryMazeCHICA
{
    public sealed class Normal_State : IState
    {
        private Normal_State() { }
        public static Normal_State Instance { get; } = new Normal_State();
        static Random random;
        public string Name => "Normal";

        public void Eat_Apple(Player player)
        {
            player.Heal();
            player.State = Super_State.Instance;
        }
        public void Take_Diamond(Player player)
        {
            player.Diamonds++;

        }
        public void Hit_Ghost(Player player)
        {

            player.Lose_Energy(random.Next(20, 31));
        }
    }
}
