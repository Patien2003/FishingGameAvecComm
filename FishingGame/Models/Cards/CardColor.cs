using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishingGame
{
    public readonly struct CardColor : IEquatable<CardColor>
    {
        public static CardColor Club { get; } = new CardColor("Trèfle");
        public static CardColor Diamond { get; } = new CardColor("Carreau");
        public static CardColor Heart { get; } = new CardColor("Coeur");
        public static CardColor Spade { get; } = new CardColor("Pique");

        public string Name { get; }

        private CardColor(string name)
        {
            Name = name;
        }

        public override string ToString() => Name;

        public bool Equals(CardColor other) => string.Equals(Name, other.Name, StringComparison.Ordinal);

        public override bool Equals(object obj) => obj is CardColor other && Equals(other);

        public override int GetHashCode() => Name?.GetHashCode() ?? 0;

        public static bool operator ==(CardColor left, CardColor right) => left.Equals(right);
        public static bool operator !=(CardColor left, CardColor right) => !(left == right);
    }
}
