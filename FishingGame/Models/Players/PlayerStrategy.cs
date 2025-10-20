using FishingGame.Enums;
using FishingGame.Models.Cards;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FishingGame.Models.Players
{
  //Interface pour les strategies de jeu des joueurs
 
    public interface IPlayerStrategy
    {
     
        // Selectionne une carte à jouer parmi les cartes jouables
   
        Card SelectCardToPlay(Player player, List<Card> playableCards, GameBoard gameBoard);

        
        // Choisit une couleur quand un Valet est joue (effet changement de couleur)
        
        CardColor ChooseColor(Player player, GameBoard gameBoard);

        
        // Determine si le joueur doit contrer une attaque avec un 2
        
        bool ShouldCounterAttack(Player player, int currentPenalty, GameBoard gameBoard);

        
        // Notifie la strategie qu'un joueur n'a plus qu'une carte
        
        void NotifyPlayerHasOneCard(Player targetPlayer, Player currentPlayer);

        
        // Notifie la strategie de la carte jouee par un adversaire
        
        void NotifyCardPlayed(Player player, Card card, GameBoard gameBoard);
        //Card SelectCardToPlay(Player player, List<Card> playableCards, GameBoard gameBoard);
    }

    
    // Strategie de base pour les joueurs normaux
    
    public class BasicStrategy : IPlayerStrategy
    {
        protected Random _random = new Random();

        public virtual Card SelectCardToPlay(Player player, List<Card> playableCards, GameBoard gameBoard)
        {
            if (playableCards.Count == 0)
                return new Card(CardValue.None, CardColor.Club);

            // Strategie simple : choisir une carte au hasard
            return playableCards[_random.Next(playableCards.Count)];
        }

        public virtual CardColor ChooseColor(Player player, GameBoard gameBoard)
        {
            // Choisir la couleur la plus presente dans la main
            var colorGroups = player.Hand
                .Where(c => c.Value != CardValue.Jack) // Exclure les Valets
                .GroupBy(c => c.Color)
                .OrderByDescending(g => g.Count())
                .ToList();

            return colorGroups.Count > 0 ? colorGroups[0].Key : GetRandomColor();
        }

        public virtual bool ShouldCounterAttack(Player player, int currentPenalty, GameBoard gameBoard)
        {
            // Contre-attaquer seulement si on a un 2 et que la penalite n'est pas trop elevee
            var hasTwo = player.Hand.Any(c => c.Value == CardValue.Two);
            return hasTwo && currentPenalty <= 4; // Limite raisonnable
        }

        public virtual void NotifyPlayerHasOneCard(Player targetPlayer, Player currentPlayer)
        {
            // La strategie de base ne reagit pas specialement
        }

        public virtual void NotifyCardPlayed(Player player, Card card, GameBoard gameBoard)
        {
            // La strategie de base ne reagit pas aux cartes jouees par les adversaires
        }

        protected CardColor GetRandomColor()
        {
            var colors = new[] { CardColor.Club, CardColor.Diamond, CardColor.Heart, CardColor.Spade };
            return colors[_random.Next(colors.Length)];
        }

        protected int GetCardPoints(Card card)
        {
            switch (card.Value)
            {
                case CardValue.Ace:
                    return 11;

                case CardValue.Jack:
                case CardValue.Queen:
                case CardValue.King:
                    return 2;

                default:
                    return (int)card.Value;
            }
        }
    }

    
    // Strategie de minimisation des points (pour le joueur special)
    
    public class PointMinimizationStrategy : BasicStrategy
    {
        private readonly Dictionary<Player, bool> _playersWithOneCard = new Dictionary<Player, bool>();
        private readonly List<Card> _recentlyPlayedCards = new List<Card>();

        public override Card SelectCardToPlay(Player player, List<Card> playableCards, GameBoard gameBoard)
        {
            if (playableCards.Count == 0)
                return new Card(CardValue.None, CardColor.Club);

            // Filtrer les cartes selon la strategie anti-fin pour les joueurs avec une carte
            var filteredCards = ApplyAntiFinishStrategy(player, playableCards, gameBoard);

            if (filteredCards.Count > 0)
            {
                playableCards = filteredCards;
            }

            // Strategie principale : minimiser les points en se debarrassant des cartes à haute valeur
            return playableCards
                .OrderByDescending(c => GetCardPoints(c)) // Jouer les cartes avec le plus de points en premier
                .ThenBy(c => c.Value.HasSpecialEffect() ? 0 : 1) // Privilegier les cartes speciales
                .First();
        }

        public override CardColor ChooseColor(Player player, GameBoard gameBoard)
        {
            // Choisir la couleur qui nous fera le moins de points si on doit la garder
            var colorPoints = player.Hand
                .Where(c => c.Value != CardValue.Jack)
                .GroupBy(c => c.Color)
                .Select(g => new { Color = g.Key, TotalPoints = g.Sum(GetCardPoints) })
                .OrderBy(x => x.TotalPoints) // Choisir la couleur avec le moins de points
                .ToList();

            return colorPoints.Count > 0 ? colorPoints[0].Color : GetRandomColor();
        }

        public override bool ShouldCounterAttack(Player player, int currentPenalty, GameBoard gameBoard)
        {
            // Strategie plus agressive : contre-attaquer si ça peut aider à minimiser les points
            var hasTwo = player.Hand.Any(c => c.Value == CardValue.Two);
            if (!hasTwo) return false;

            // evaluer le risque de la penalite vs l'avantage de contre-attaquer
            var riskAssessment = AssessCounterAttackRisk(player, currentPenalty, gameBoard);
            return riskAssessment.ShouldCounter;
        }

        public override void NotifyPlayerHasOneCard(Player targetPlayer, Player currentPlayer)
        {
            // Memoriser que ce joueur n'a plus qu'une carte
            _playersWithOneCard[targetPlayer] = true;
        }

        public override void NotifyCardPlayed(Player player, Card card, GameBoard gameBoard)
        {
            // Garder une trace des cartes recemment jouees pour adapter la strategie
            _recentlyPlayedCards.Add(card);
            // Garder seulement les 10 dernières
            if (_recentlyPlayedCards.Count > 10)
            {
                _recentlyPlayedCards.RemoveAt(0);
            }
        }

        
        // Applique la strategie pour empecher un joueur de finir quand il n'a plus qu'une carte
        private List<Card> ApplyAntiFinishStrategy(Player currentPlayer, List<Card> playableCards, GameBoard gameBoard)
        {
            var playersAboutToWin = _playersWithOneCard.Where(kv => kv.Value).Select(kv => kv.Key).ToList();

            if (playersAboutToWin.Count == 0)
                return playableCards;

            // Verifier si on peut empecher un joueur de gagner
            var threateningPlayer = GetMostThreateningPlayer(playersAboutToWin, gameBoard);
            if (threateningPlayer == null)
                return playableCards;

            // Si le joueur menaçant est le prochain joueur, essayer de le bloquer
            if (IsPlayerNext(threateningPlayer, gameBoard))
            {
                return GetBlockingCards(currentPlayer, playableCards, gameBoard);
            }

            return playableCards;
        }

        
        // Identifie le joueur le plus menaçant (celui qui risque de gagner)
        private Player GetMostThreateningPlayer(List<Player> playersWithOneCard, GameBoard gameBoard)
        {
            // Prioriser les joueurs qui jouent juste après nous
            return playersWithOneCard
                .OrderBy(p => GetTurnsUntilPlay(p, gameBoard))
                .ThenBy(p => p.Points) // Les joueurs avec moins de points sont plus dangereux
                .FirstOrDefault();
        }
        // Calcule le nombre de tours avant qu'un joueur ne joue
        private int GetTurnsUntilPlay(Player player, GameBoard gameBoard)
        {
            var currentIndex = gameBoard.CurrentPlayerIndex;
            var playerIndex = gameBoard.Players.IndexOf(player);
            var direction = gameBoard.Direction;

            if (direction == GameDirection.Clockwise)
            {
                return playerIndex > currentIndex ? playerIndex - currentIndex : playerIndex + gameBoard.Players.Count - currentIndex;
            }
            else
            {
                return currentIndex > playerIndex ? currentIndex - playerIndex : currentIndex + gameBoard.Players.Count - playerIndex;
            }
        }

        // Verifie si un joueur est le prochain à jouer
        private bool IsPlayerNext(Player player, GameBoard gameBoard)
        {
            var nextIndex = gameBoard.Direction == GameDirection.Clockwise
                ? (gameBoard.CurrentPlayerIndex + 1) % gameBoard.Players.Count
                : (gameBoard.CurrentPlayerIndex - 1 + gameBoard.Players.Count) % gameBoard.Players.Count;

            return gameBoard.Players[nextIndex] == player;
        }

        
        // Obtient les cartes qui peuvent bloquer un joueur
        private List<Card> GetBlockingCards(Player currentPlayer, List<Card> playableCards, GameBoard gameBoard)
        {
            var blockingCards = new List<Card>();

            // Privilegier les cartes qui forcent le joueur suivant à piocher ou sauter son tour
            var disruptiveCards = playableCards.Where(c =>
            // Force à piocher
                c.Value == CardValue.Two ||
                // Saute le tour
                c.Value == CardValue.Ace ||
                // Change la couleur (peut destabiliser)
                c.Value == CardValue.Jack    
            ).ToList();

            if (disruptiveCards.Count > 0)
            {
                return disruptiveCards;
            }

            //Sinon, privilegier les cartes de meme couleur que la carte du dessus
            //pour ne pas donner d'options au joueur suivant
            var topCard = gameBoard.DepositStack.Peek();
            var sameColorCards = playableCards.Where(c => c.Color.Equals(topCard.Color)).ToList();

            return sameColorCards.Count > 0 ? sameColorCards : playableCards;
        }

        
        // evalue le risque d'une contre-attaque
        private CounterAttackRisk AssessCounterAttackRisk(Player player, int currentPenalty, GameBoard gameBoard)
        {
            var risk = new CounterAttackRisk();

            // Avantages
            risk.Advantages.Add("elimine un 2 de la main (carte à haute priorite)");
            risk.Advantages.Add("Peut transferer la penalite à un adversaire");

            // Desavantages
            if (currentPenalty >= 4)
            {
                risk.Disadvantages.Add($"Penalite elevee ({currentPenalty * 2} cartes) risque de retomber sur nous");
            }

            // Analyser la position des joueurs
            var playersWithOneCard = _playersWithOneCard.Count(kv => kv.Value);
            if (playersWithOneCard > 0)
            {
                risk.Disadvantages.Add($"{playersWithOneCard} joueur(s) proche(s) de la victoire");
            }

            // Calculer le score de risque
            risk.RiskScore = risk.Disadvantages.Count - risk.Advantages.Count;
            // Seuil de risque acceptable
            risk.ShouldCounter = risk.RiskScore <= 1; 

            return risk;
        }
    }
    
    // Resultat de l'evaluation de risque pour une contre-attaque
    public class CounterAttackRisk
    {
        public List<string> Advantages { get; } = new List<string>();
        public List<string> Disadvantages { get; } = new List<string>();
        public int RiskScore { get; set; }
        public bool ShouldCounter { get; set; }
    }

    
    // Strategie agressive pour bloquer les autres joueurs
    public class AggressiveStrategy : BasicStrategy
    {
        public override Card SelectCardToPlay(Player player, List<Card> playableCards, GameBoard gameBoard)
        {
            // Privilegier les cartes qui perturbent les adversaires
            var disruptiveCards = playableCards
                .Where(c => c.Value == CardValue.Two || c.Value == CardValue.Ace || c.Value == CardValue.Ten)
                .ToList();

            if (disruptiveCards.Count > 0)
            {
                return disruptiveCards.OrderByDescending(c => GetDisruptionPower(c)).First();
            }

            return base.SelectCardToPlay(player, playableCards, gameBoard);
        }

        private int GetDisruptionPower(Card card)
        {
            switch (card.Value)
            {
                case CardValue.Two:
                    return 3;
                case CardValue.Ace:
                    return 2;
                case CardValue.Ten:
                    return 1;
                default:
                    return 0;
            }
        }

    }

    
    // Strategie defensive pour se proteger
    public class DefensiveStrategy : BasicStrategy
    {
        public override Card SelectCardToPlay(Player player, List<Card> playableCards, GameBoard gameBoard)
        {
            // eviter les cartes qui pourraient causer des represailles
            var safeCards = playableCards
                // eviter les 2 qui attirent les contre-attaques
                .Where(c => c.Value != CardValue.Two)
                .ToList();

            if (safeCards.Count > 0)
            {
                return safeCards.OrderBy(c => GetCardPoints(c)).First(); 
                // Jouer les cartes avec le moins de points
            }

            return base.SelectCardToPlay(player, playableCards, gameBoard);
        }
    }

    
    // Fabrique de strategies
    public static class StrategyFactory
    {
        public static IPlayerStrategy CreateStrategy(StrategyType type)
        {
            switch (type)
            {
                case StrategyType.PointMinimization:
                    return new PointMinimizationStrategy();
                case StrategyType.Aggressive:
                    return new AggressiveStrategy();
                case StrategyType.Defensive:
                    return new DefensiveStrategy();
                default:
                    return new BasicStrategy();
            }

        }

        public static IPlayerStrategy CreateRandomStrategy()
        {
            var values = Enum.GetValues(typeof(StrategyType));
            var random = new Random();
            var randomType = (StrategyType)values.GetValue(random.Next(values.Length));
            return CreateStrategy(randomType);
        }
    }

    
    // Types de strategies disponibles
    public enum StrategyType
    {
        Basic,
        PointMinimization,
        Aggressive,
        Defensive
    }
}
