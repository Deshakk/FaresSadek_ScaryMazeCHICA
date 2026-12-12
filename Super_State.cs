using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FaresSadek_ScaryMazeCHICA
{
    public sealed class Super_State : IState
    {
        private Super_State() { }
        public static Super_State Instance { get; } = new Super_State();
        public string Name => "Super";

        public void Eat_Apple(Player player)
        {
            player.Heal();
        }
        public void Take_Diamond(Player player)
        {
            player.Diamonds += 2;
        }
        public void Hit_Ghost(Player player)
        {
            player.State = Normal_State.Instance;
        }
    }
}
