using FishingGame.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FishingGame.Models.Cards
{
    public struct Card
    {
        public CardValue Value { get; }
        public CardColor Color { get; }

        public Card(CardValue value, CardColor color)
        {
            Value = value;
            Color = color;
        }

        
       //Obtient l'effet special de la carte
        public CardEffect Effect => Value.GetEffect();

        
       //Verifie si la carte a un effet special
        public bool HasSpecialEffect => Effect != CardEffect.None;

        
       //Obtient les points de la carte selon les règles du jeu
        public int Points => Value.GetPoints();

        public override string ToString() => $"{Value.GetDisplayName()} de {Color}";

        public override bool Equals(object obj) =>
            obj is Card card && Value == card.Value && Color.Equals(card.Color);

         public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + (int)Value;
            hash = hash * 31 + Color.GetHashCode();
            return hash;
        }
    }
        
       //Verifie si cette carte peut etre jouee sur une autre carte
        public bool CanPlayOn(Card otherCard)
        {
            if (!otherCard.Value.IsValid()) 
                //Si l'autre carte n'est pas valide (pile vide)
                return true;

            // Le Valet peut etre joue sur n'importe quelle carte sauf un 2
            if (Value == CardValue.Jack)
                return otherCard.Value != CardValue.Two;

            // Règle normale : meme couleur ou meme valeur
            return Color.Equals(otherCard.Color) || Value == otherCard.Value;
        }

        
       //Obtient une description de l'effet de la carte
        public string GetEffectDescription()
        {
            return HasSpecialEffect ? $"{Effect.GetEmoji()} {Effect.GetDescription()}" : "Aucun effet";
        }
    }
}