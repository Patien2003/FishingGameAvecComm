using FishingGame.Models.Cards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishingGame
{
    public class DrawStack
    {
        private Stack<Card> _cards;

        public int Count => _cards.Count;
        public bool IsEmpty => _cards.Count == 0;

        public DrawStack()
        {
            _cards = new Stack<Card>();
        }

        public DrawStack(List<Card> cards) : this()
        {
            foreach (var card in cards)
            {
                _cards.Push(card);
            }
        }

        public void AddCard(Card card)
        {
            _cards.Push(card);
        }

        public void AddCards(List<Card> cards)
        {
            foreach (var card in cards)
            {
                _cards.Push(card);
            }
        }

        public Card DrawCard()
        {
            if (_cards.Count == 0)
                throw new InvalidOperationException("La pile de pioche est vide");

            return _cards.Pop();
        }

        public List<Card> DrawCards(int count)
        {
            var drawnCards = new List<Card>();

            for (int i = 0; i < count && _cards.Count > 0; i++)
            {
                drawnCards.Add(_cards.Pop());
            }

            return drawnCards;
        }

        public Card Peek()
        {
            if (_cards.Count == 0)
                throw new InvalidOperationException("La pile de pioche est vide");

            return _cards.Peek();
        }

        public void Shuffle()
        {
            var cardsList = _cards.ToList();
            var random = new Random();

            // Melanger
            int n = cardsList.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                (cardsList[k], cardsList[n]) = (cardsList[n], cardsList[k]);
            }

            _cards = new Stack<Card>(cardsList);
        }

        public void ReinitializeFromDepositStack(DepositStack depositStack)
        {
            if (depositStack.Count <= 1)
                return;

            // Prendre toutes les cartes sauf la dernière
            var cards = depositStack.TakeAllExceptLast();
            AddCards(cards);
            Shuffle();
        }
    }
}
