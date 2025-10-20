using FishingGame.Models.Cards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FishingGame.Models.Players
{
    public class Player : Person
    {
        public List<Card> Hand { get; } = new List<Card>();
        public int Points => CalculatePoints();
        public bool HasOneCardLeft => Hand.Count == 1;
        public IPlayerStrategy Strategy { get; set; }

        public Player(string firstName, string lastName, IPlayerStrategy strategy = null) : base(firstName, lastName)
        {
            Strategy = strategy ?? new BasicStrategy();
        }

        public void AddCard(Card card) => Hand.Add(card);

        public bool RemoveCard(Card card) => Hand.Remove(card);

        public Card SelectCardToPlay(List<Card> playableCards, GameBoard gameBoard)
        {
            return Strategy.SelectCardToPlay(this, playableCards, gameBoard);
        }

        public CardColor ChooseColor(GameBoard gameBoard)
        {
            return Strategy.ChooseColor(this, gameBoard);
        }

        public bool ShouldCounterAttack(int currentPenalty, GameBoard gameBoard)
        {
            return Strategy.ShouldCounterAttack(this, currentPenalty, gameBoard);
        }

        public void NotifyPlayerHasOneCard(Player targetPlayer)
        {
            Strategy.NotifyPlayerHasOneCard(targetPlayer, this);
        }

        public void NotifyCardPlayed(Player player, Card card, GameBoard gameBoard)
        {
            Strategy.NotifyCardPlayed(player, card, gameBoard);
        }

        private int CalculatePoints()
        {
            int points = 0;

            foreach (var card in Hand)
            {
                switch (card.Value)
                {
                    case CardValue.Ace:
                        points += 11;
                        break;

                    case CardValue.Jack:
                    case CardValue.Queen:
                    case CardValue.King:
                        points += 2;
                        break;

                    default:
                        points += (int)card.Value;
                        break;
                }
            }

            return points;
        }

        //internal void AddCard(Card card)
        //{
        //    throw new NotImplementedException();
        //}
    }
}