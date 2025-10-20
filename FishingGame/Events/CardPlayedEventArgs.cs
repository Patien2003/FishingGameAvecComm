using FishingGame.Enums;
using FishingGame.Models.Cards;
using FishingGame.Models.Players;
using FishingGame.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishingGame.Events
{
    
   //Arguments d'evenement pour une carte jouee
    public class CardPlayedEventArgs : PlayerEventArgs
    {
        
       //Carte qui a ete jouee
        public Card Card { get; }

        
       //Effet de la carte jouee
        public CardEffect Effect { get; }

        
       //Carte actuellement au sommet de la pile de depôt avant que la carte ne soit jouee
        public Card? PreviousTopCard { get; }

        
       //Timestamp du moment où la carte a ete jouee
        public DateTime Timestamp { get; }

     
        public CardPlayedEventArgs(Player player, Card card, Card? previousTopCard = null)
            : base(player)
        {
            Card = card;
            Effect = card.Value.GetEffect();
            PreviousTopCard = previousTopCard;
            Timestamp = DateTime.Now;
        }

        
       //Obtient une description detaillee de l'action
        public string GetActionDescription()
        {
            var effectDescription = Effect != CardEffect.None
                ? $" ({Effect.GetEmoji()} {Effect.GetDescription()})"
                : "";

            return $"{Player} a joue {Card}{effectDescription}";
        }

        
       //Verifie si la carte jouee a un effet special
        public bool HasSpecialEffect()
        {
            return Effect != CardEffect.None;
        }

        public override string ToString()
        {
            return GetActionDescription();
        }


        private void OnCardPlayedEvent(object sender, CardPlayedEventArgs e)
        {
            var effectInfo = e.Effect != CardEffect.None
                ? $" {e.Effect.GetEmoji()} {e.Effect.GetDescription()}"
                : "";

            Log($" {e.Player} joue {e.Card} sur {(e.PreviousTopCard.HasValue ? e.PreviousTopCard.ToString() : "vide")}{effectInfo}",
                LogLevel.CardPlayed);

            // Log supplementaire pour les effets speciaux
            if (e.HasSpecialEffect())
            {
                LogSpecialEffect(e.Effect, $"{e.Player} a declenche un effet special");
            }
        }

        private void Log(string v, LogLevel cardPlayed)
        {
            throw new NotImplementedException();
        }

        private void LogSpecialEffect(CardEffect effect, string v)
        {
            throw new NotImplementedException();
        }
    }


    
   //Arguments d'evenement de base pour les actions des joueurs
    public class PlayerEventArgs : EventArgs
    {
        
       //Joueur concerne par l'evenement
        public Player Player { get; }

        public PlayerEventArgs(Player player)
        {
            Player = player;
        }
    }
}