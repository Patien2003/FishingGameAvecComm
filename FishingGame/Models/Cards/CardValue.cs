using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FishingGame.Models.Cards
{
    public enum CardValue
    {
   
       //Valeur speciale pour indiquer une carte invalide
        None = 0,

        Ace = 1,
        Two,

        Three,

        Four,

        Five,

        Six,

        Seven,

        Eight,

        Nine,

        Ten,

        Jack,

        Queen,

        King
    }

    
   //Extension methods pour CardValue
    public static class CardValueExtensions
    {
        
       //Verifie si la valeur de carte est valide (differente de None)
        public static bool IsValid(this CardValue value)
        {
            return value != CardValue.None && value >= CardValue.Ace && value <= CardValue.King;
        }

        
       //Obtient le nom affichable de la valeur
        public static string GetDisplayName(this CardValue value)
        {
            switch (value)
            {
                case CardValue.Ace:
                    return "As";
                case CardValue.Jack:
                    return "Valet";
                case CardValue.Queen:
                    return "Dame";
                case CardValue.King:
                    return "Roi";
                case CardValue.None:
                    return "Aucune";
                default:
                    return ((int)value).ToString();
            }
        }

        
       //Obtient le nombre de points selon les règles du jeu
        public static int GetPoints(this CardValue value)
        {
            switch (value)
            {
                case CardValue.Ace:
                    return 11;
                case CardValue.Jack:
                case CardValue.Queen:
                case CardValue.King:
                    return 2;
                case CardValue.None:
                    return 0;
                default:
                    return (int)value;
            }
        }
    }
}
