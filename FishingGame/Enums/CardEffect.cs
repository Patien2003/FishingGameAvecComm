using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FishingGame.Models.Cards;
namespace FishingGame.Enums
{
    
   //Effets speciaux des cartes
    public enum CardEffect
    {
        
       //Aucun effet special
        None,

        
       //Change la couleur (Valet)
        ChangeColor,



        
       //Saute le prochain joueur (As)
        SkipNextPlayer,

        
       //Change la direction du jeu (10)
        ReverseDirection,

        
       //Oblige le prochain joueur à piocher 2 cartes (2)
        DrawTwo,

        
       //Contre-attaque avec un 2 (double la penalite)
        CounterAttack
    }

    
   //Extension methods pour CardEffect
    public static class CardEffectExtensions
    {
        
       //Obtient l'effet d'une carte en fonction de sa valeur
        public static CardEffect GetEffect(this CardValue cardValue)
        {
            switch (cardValue)
            {
                case CardValue.Ace:
                    return CardEffect.SkipNextPlayer;
                case CardValue.Two:
                    return CardEffect.DrawTwo;
                case CardValue.Ten:
                    return CardEffect.ReverseDirection;
                case CardValue.Jack:
                    return CardEffect.ChangeColor;
                default:
                    return CardEffect.None;
            }
        }

        
       //Verifie si la carte a un effet special
        public static bool HasSpecialEffect(this CardValue cardValue)
        {
            return GetEffect(cardValue) != CardEffect.None;
        }

        
       //Obtient la description de l'effet
        public static string GetDescription(this CardEffect effect)
        {
            switch (effect)
            {
                case CardEffect.ChangeColor:
                    return "Change la couleur";
                case CardEffect.SkipNextPlayer:
                    return "Saute le prochain joueur";
                case CardEffect.ReverseDirection:
                    return "Inverse la direction du jeu";
                case CardEffect.DrawTwo:
                    return "Prochain joueur pioche 2 cartes";
                case CardEffect.CounterAttack:
                    return "Contre-attaque (double la penalite)";
                default:
                    return "Aucun effet special";
            }
        }

        
       //Obtient l'emoji representant l'effet
        public static string GetEmoji(this CardEffect effect)
        {
            switch (effect)
            {
                case CardEffect.ChangeColor:
                    return "🎨";
                case CardEffect.SkipNextPlayer:
                    return "⏭️";
                case CardEffect.ReverseDirection:
                    return "🔄";
                case CardEffect.DrawTwo:
                    return "➕2️⃣";
                case CardEffect.CounterAttack:
                    return "⚔️";
                default:
                    return "➡️";
            }
        }

        
       //Obtient le nombre de cartes à piocher pour l'effet
        public static int GetDrawPenalty(this CardEffect effect, int currentPenalty = 0)
        {
            switch (effect)
            {
                case CardEffect.DrawTwo:
                    return 2;
                case CardEffect.CounterAttack:
                    return currentPenalty * 2;
                default:
                    return 0;
            }
        }

        
       //Verifie si l'effet fait sauter le tour du prochain joueur
        public static bool SkipsNextTurn(this CardEffect effect)
        {
            return effect == CardEffect.SkipNextPlayer || effect == CardEffect.DrawTwo;
        }

        
       //Verifie si l'effet affecte la direction du jeu
        public static bool AffectsDirection(this CardEffect effect)
        {
            return effect == CardEffect.ReverseDirection;
        }

        
       //Verifie si l'effet affecte la couleur demandee
        public static bool AffectsColor(this CardEffect effect)
        {
            return effect == CardEffect.ChangeColor;
        }

        
       //Obtient la priorite de l'effet (pour le traitement)
        public static int GetPriority(this CardEffect effect)
        {
            switch (effect)
            {
                case CardEffect.CounterAttack:
                    return 100;
                    // Priorite la plus haute
                case CardEffect.DrawTwo:
                    return 90;
                case CardEffect.SkipNextPlayer:
                    return 80;
                case CardEffect.ChangeColor:
                    return 70;
                case CardEffect.ReverseDirection:
                    return 60;
                default:
                    return 0;
            }
        }
    }
}
