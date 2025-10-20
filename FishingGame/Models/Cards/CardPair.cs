using FishingGame.Models.Cards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishingGame
{
    public class CardPair
    {
        public List<Card> Cards { get; } = new List<Card>();

        public CardPair()
        {
            Initialize();
        }

        private void Initialize()
        {
            var colors = new[] { CardColor.Club, CardColor.Diamond, CardColor.Heart, CardColor.Spade };
            var values = Enum.GetValues(typeof(CardValue)).Cast<CardValue>();

            foreach (var color in colors)
            {
                foreach (var value in values)
                {
                    Cards.Add(new Card(value, color));
                }
            }
        }

        public void Shuffle()
        {
            Random rng = new Random();
            int n = Cards.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (Cards[k], Cards[n]) = (Cards[n], Cards[k]);
            }
        }
    }
}
