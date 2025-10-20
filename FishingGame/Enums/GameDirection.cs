using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishingGame.Enums
{
    
   //Direction du jeu (horaire ou anti-horaire)
    public enum GameDirection
    {
        
       //Sens horaire (par defaut)
        Clockwise,

        
       //Sens anti-horaire
        CounterClockwise
    }

    
   //Extension methods pour GameDirection
    public static class GameDirectionExtensions
    {
        
       //Inverse la direction du jeu
        public static GameDirection Reverse(this GameDirection direction)
        {
            return direction == GameDirection.Clockwise
                ? GameDirection.CounterClockwise
                : GameDirection.Clockwise;
        }

        
       //Retourne le symbole representant la direction
        public static string GetSymbol(this GameDirection direction)
        {
            return direction == GameDirection.Clockwise ? "->" : "<-";
        }

        
       //Retourne la description textuelle de la direction
        public static string GetDescription(this GameDirection direction)
        {
            return direction == GameDirection.Clockwise ? "horaire" : "anti-horaire";
        }
    }
}