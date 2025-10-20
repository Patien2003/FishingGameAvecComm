using FishingGame.Models.Cards;
using FishingGame.Models.Players;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FishingGame
{
    public class GameBoard
    {
        public DrawStack DrawStack { get; set; }
        public DepositStack DepositStack { get; set; }
        public List<Player> Players { get; private set; }
        public GameDirection Direction { get; set; }
        public Player CurrentPlayer { get; private set; }
        public int CurrentPlayerIndex { get; private set; }

        //Proprietes pour gerer les effets speciaux
        public bool SkipNextPlayer { get; set; }
        public int DrawPenalty { get; set; }
        public CardColor? RequestedColor { get; set; }

        public GameBoard()
        {
            DrawStack = new DrawStack();
            DepositStack = new DepositStack();
            Players = new List<Player>();
            Direction = GameDirection.Clockwise;
            SkipNextPlayer = false;
            DrawPenalty = 0;
        }

        public void AddPlayer(Player player)
        {
            Players.Add(player);
        }

        public void SetCurrentPlayer(int index)
        {
            if (index >= 0 && index < Players.Count)
            {
                CurrentPlayerIndex = index;
                CurrentPlayer = Players[index];
            }
        }

        public void MoveToNextPlayer()
        {
            if (SkipNextPlayer)
            {
                SkipNextPlayer = false;
                //Saute un tour supplementaire
                MoveToNextPlayerInternal();
            }

            MoveToNextPlayerInternal();
        }

        private void MoveToNextPlayerInternal()
        {
            if (Direction == GameDirection.Clockwise)
            {
                CurrentPlayerIndex = (CurrentPlayerIndex + 1) % Players.Count;
            }
            else
            {
                CurrentPlayerIndex = (CurrentPlayerIndex - 1 + Players.Count) % Players.Count;
            }

            CurrentPlayer = Players[CurrentPlayerIndex];
        }

        public void ReverseDirection()
        {
            Direction = Direction == GameDirection.Clockwise
                ? GameDirection.CounterClockwise
                : GameDirection.Clockwise;
        }

        public bool CanPlayCard(Card card)
        {
            if (DepositStack.IsEmpty)
                return true;

            var topCard = DepositStack.Peek();

            //Le Valet peut etre joue sur n'importe quelle carte sauf un 2
            if (card.Value == CardValue.Jack)
                return topCard.Value != CardValue.Two;

            //Verifier si la carte peut etre jouee (meme couleur ou meme valeur)
            return card.Color.Equals(topCard.Color) || card.Value == topCard.Value;
        }

        public void ApplyCardEffect(Card card)
        {
            switch (card.Value)
            {
                case CardValue.Ace:
                    SkipNextPlayer = true;
                    break;

                case CardValue.Two:
                    DrawPenalty += 2;
                    SkipNextPlayer = true;
                    break;

                case CardValue.Ten:
                    ReverseDirection();
                    break;

                case CardValue.Jack:
                    //La couleur sera choisie par le joueur (simulee ici)
                    RequestedColor = GetRandomColor(card.Color);
                    break;
            }
        }

        private CardColor GetRandomColor(CardColor currentColor)
        {
            var colors = new[] { CardColor.Club, CardColor.Diamond, CardColor.Heart, CardColor.Spade };
            var availableColors = colors.Where(c => !c.Equals(currentColor)).ToArray();
            var random = new Random();
            return availableColors[random.Next(availableColors.Length)];
        }

        public void ResetTurnEffects()
        {
            DrawPenalty = 0;
            RequestedColor = null;
        }
    }

    public enum GameDirection
    {
        Clockwise,
        CounterClockwise
    }
}
