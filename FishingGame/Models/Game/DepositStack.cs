using FishingGame.Models.Cards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishingGame
{
    public class DepositStack
    {
        private Stack<Card> _cards;

        public int Count => _cards.Count;
        public bool IsEmpty => _cards.Count == 0;

        public DepositStack()
        {
            _cards = new Stack<Card>();
        }

        public void DepositCard(Card card)
        {
            _cards.Push(card);
        }

        public Card Peek()
        {
            if (_cards.Count == 0)
                throw new InvalidOperationException("La pile de depôt est vide");

            return _cards.Peek();
        }

        public Card TakeTopCard()
        {
            if (_cards.Count == 0)
                throw new InvalidOperationException("La pile de depôt est vide");

            return _cards.Pop();
        }

        public List<Card> TakeAllCards()
        {
            var allCards = _cards.ToList();
            _cards.Clear();
            return allCards;
        }

        public List<Card> TakeAllExceptLast()
        {
            if (_cards.Count <= 1)
                return new List<Card>();

            var allCards = _cards.ToList();
            var lastCard = allCards[0];
            //La carte du dessus (dernière deposee)
            var otherCards = allCards.GetRange(1, allCards.Count - 1);

            _cards.Clear();
            _cards.Push(lastCard); 
            //Remettre la dernière carte

            return otherCards;
        }

        public void Clear()
        {
            _cards.Clear();
        }

        public Card GetCurrentTopCard()
        {
            return Peek();
        }

        public bool CanPlayOnTop(Card card)
        {
            if (IsEmpty)
                return true;

            var topCard = Peek();

            // Règles speciales pour le Valet et le 2
            if (topCard.Value == CardValue.Two && card.Value != CardValue.Two)
                return false;

            if (card.Value == CardValue.Jack)
                return topCard.Value != CardValue.Two;

            // Règle normale : meme couleur ou meme valeur
            return card.Color.Equals(topCard.Color) || card.Value == topCard.Value;
        }
    }
}
