using FishingGame.Models.Cards;
using FishingGame.Models.Players;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FishingGame
{
    public class PlayerEventArgs : EventArgs
    {
        public Player Player { get; }
        public Card? Card { get; }

        public PlayerEventArgs(Player player, Card? card = null)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
            Card = card;
        }
    }
}
