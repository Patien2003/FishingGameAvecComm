using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FishingGame.Events;
using FishingGame.Models.Cards;
using FishingGame.Models.Players;

namespace FishingGame.Models.Game
{
    public class FishingGames
    {
        private readonly GameBoard _gameBoard;
        private readonly CardPair _cardPair;
        private Player _strategyPlayer;
        private bool _gameEnded;
        private int _turnCount;

        //AJOUT: Propriete pour le delai configurable
        public int GameDelayMs { get; set; } = 6000; // 500ms ou 100ms POUR ALLER VIDE
        public int TurnCount => _turnCount;
        public event EventHandler<GameEventArgs> GameEvent;
        public event EventHandler<PlayerEventArgs> PlayerEvent;
        public event EventHandler<PlayerEventArgs> PlayerWinEvent;
        public event EventHandler<PlayerEventArgs> PlayerOneCardLeftEvent;
        public event EventHandler<CardPlayedEventArgs> CardPlayedEvent;

        public FishingGames(List<Player> players)
        {
            _gameBoard = new GameBoard();
            _cardPair = new CardPair();
            _turnCount = 0;

            foreach (var player in players)
            {
                _gameBoard.AddPlayer(player);
            }
        }

        public async Task StartGame()
        {
            OnGameEvent(" Debut de la partie de peche!");

            SetupGame();
            await PlayGame();

            OnGameEvent(" Fin de la partie!");
        }

        private void SetupGame()
        {
            //Melanger et distribuer les cartes
            _cardPair.Shuffle();
            DistributeCards();

            //Initialiser les piles
            _gameBoard.DrawStack = new DrawStack(_cardPair.Cards);
            _gameBoard.DepositStack = new DepositStack();

            //Choisir le premier joueur aleatoirement
            var random = new Random();
            int firstPlayerIndex = random.Next(_gameBoard.Players.Count);
            _gameBoard.SetCurrentPlayer(firstPlayerIndex);

            //Choisir un joueur pour la strategie speciale
            _strategyPlayer = _gameBoard.Players[random.Next(_gameBoard.Players.Count)];

            //ASSIGNATION DES STRATeGIES
            foreach (var player in _gameBoard.Players)
            {
                if (player == _strategyPlayer)
                {
                    player.Strategy = new PointMinimizationStrategy();
                    OnGameEvent($" {player} utilise la strategie de minimisation des points!");
                }
                else
                {
                    player.Strategy = StrategyFactory.CreateRandomStrategy();
                    var strategyName = player.Strategy.GetType().Name.Replace("Strategy", "");
                    OnGameEvent($" {player} utilise une strategie {strategyName}");
                }
            }

            OnGameEvent($" {_gameBoard.CurrentPlayer} commence la partie!");
        }

        private void DistributeCards()
        {
            //MODIFICATION: 3 cartes fixes au lieu de 5-8 POUR ALLER VIDE Deborah vous avez la Possibilite de changer
            int cardsPerPlayer = 3;
            OnGameEvent($" Distribution de {cardsPerPlayer} cartes par joueur");

            for (int i = 0; i < cardsPerPlayer; i++)
            {
                foreach (var player in _gameBoard.Players)
                {
                    if (_cardPair.Cards.Count > 0)
                    {
                        var card = _cardPair.Cards[0];
                        _cardPair.Cards.RemoveAt(0);
                        player.AddCard(card);
                    }
                }
            }

            //AJOUT: Afficher les mains pour verification
            foreach (var player in _gameBoard.Players)
            {
                OnGameEvent($"{player}: {string.Join(", ", player.Hand)}");
            }
        }

        private async Task PlayGame()
        {
            while (!_gameEnded)
            {
                _turnCount++;
                await PlayTurn();

                if (CheckGameOver())
                {
                    _gameEnded = true;
                    AnnounceWinner();
                    break;
                }

                _gameBoard.MoveToNextPlayer();
                //MODIFICATION: Delai reduit
                await Task.Delay(GameDelayMs);

                //AJOUT: Limite de securite (50 TOURS LE JEU S'ARRETE MEME S'IL N'YA PAS DE GAGNANT)
                if (_turnCount > 50)
                {
                    OnGameEvent(" Limite de tours atteinte - Fin du jeu");
                    _gameEnded = true;
                    AnnounceWinner();
                    break;
                }
            }
          
        }
      

        private async Task PlayTurn()
        {
            var currentPlayer = _gameBoard.CurrentPlayer;
            OnPlayerEvent(currentPlayer);

            //MODIFICATION: Delai reduit
            await Task.Delay(GameDelayMs / 2);

            //Verifier si le joueur n'a plus qu'une carte et notifier les autres
            if (currentPlayer.Hand.Count == 1)
            {
                OnPlayerOneCardLeftEvent(currentPlayer);
                foreach (var player in _gameBoard.Players.Where(p => p != currentPlayer))
                {
                    player.NotifyPlayerHasOneCard(currentPlayer);
                }
            }

            //Obtenir les cartes jouables
            var playableCards = currentPlayer.Hand
                .Where(card => _gameBoard.DepositStack.CanPlayOnTop(card))
                .ToList();

            Card cardToPlay = currentPlayer.SelectCardToPlay(playableCards, _gameBoard);

            if (cardToPlay.Value != CardValue.None)
            {
                PlayCard(currentPlayer, cardToPlay);
                //MODIFICATION: Delai reduit
                await Task.Delay(GameDelayMs / 2);

                foreach (var player in _gameBoard.Players.Where(p => p != currentPlayer))
                {
                    player.NotifyCardPlayed(currentPlayer, cardToPlay, _gameBoard);
                }
            }
            else
            {
                DrawCard(currentPlayer);
                //MODIFICATION: Delai reduit
                await Task.Delay(GameDelayMs / 2);
            }

            //Gerer les penalites de pioche
            if (_gameBoard.DrawPenalty > 0)
            {
                await HandleDrawPenalty();
            }
        }

        private void PlayCard(Player player, Card card)
        {
            //Sauvegarder la carte du dessus avant de jouer
            Card? previousTopCard = null;
            if (!_gameBoard.DepositStack.IsEmpty)
            {
                previousTopCard = _gameBoard.DepositStack.Peek();
            }

            player.RemoveCard(card);
            _gameBoard.DepositStack.DepositCard(card);

            //Utiliser l'EventArgs avec la carte precedente
            OnCardPlayedEvent(player, card, previousTopCard);
            _gameBoard.ApplyCardEffect(card);

            OnGameEvent($"{player} joue {card}");

            if (card.Value == CardValue.Jack)
            {
                var chosenColor = player.ChooseColor(_gameBoard);
                _gameBoard.RequestedColor = chosenColor;
                OnGameEvent($" {player} change la couleur en {chosenColor}");
            }
        }

        protected virtual void OnCardPlayedEvent(Player player, Card card, Card? previousTopCard)
        {
            CardPlayedEvent?.Invoke(this, new CardPlayedEventArgs(player, card, previousTopCard));
        }

        private void DrawCard(Player player)
        {
            if (_gameBoard.DrawStack.IsEmpty)
            {
                ReplenishDrawStack();
            }

            if (!_gameBoard.DrawStack.IsEmpty)
            {
                var card = _gameBoard.DrawStack.DrawCard();
                player.AddCard(card);
                OnGameEvent($"{player} pioche une carte");
            }
            else
            {
                OnGameEvent($"💥 La pile de pioche est vide! {player} passe son tour");
            }
        }

        private async Task HandleDrawPenalty()
        {
            if (_gameBoard.DrawPenalty > 0)
            {
                var penaltyPlayer = _gameBoard.CurrentPlayer;

                if (penaltyPlayer.ShouldCounterAttack(_gameBoard.DrawPenalty, _gameBoard))
                {
                    if (penaltyPlayer.Hand.Any(c => c.Value == CardValue.Two))
                    {
                        var counterCard = penaltyPlayer.Hand.First(c => c.Value == CardValue.Two);
                        OnGameEvent($"⚔️ {penaltyPlayer} contre-attaque avec un {counterCard.Value}!");
                        PlayCard(penaltyPlayer, counterCard);
                        //MODIFICATION: Delai reduit
                        await Task.Delay(GameDelayMs / 3);
                        return;
                    }
                }

                OnGameEvent($"⚡ {penaltyPlayer} doit piocher {_gameBoard.DrawPenalty} cartes!");

                for (int i = 0; i < _gameBoard.DrawPenalty; i++)
                {
                    if (_gameBoard.DrawStack.IsEmpty)
                    {
                        ReplenishDrawStack();
                        if (_gameBoard.DrawStack.IsEmpty) break;
                    }

                    var card = _gameBoard.DrawStack.DrawCard();
                    penaltyPlayer.AddCard(card);
                    //MODIFICATION: Delai reduit
                    await Task.Delay(GameDelayMs / 4);
                }

                _gameBoard.DrawPenalty = 0;
                _gameBoard.MoveToNextPlayer();
            }
        }

        private void ReplenishDrawStack()
        {
            if (_gameBoard.DepositStack.Count > 1)
            {
                OnGameEvent("🔄 Recyclage de la pile de depôt en pile de pioche");
                _gameBoard.DrawStack.ReinitializeFromDepositStack(_gameBoard.DepositStack);
            }
        }

        private bool CheckGameOver()
        {
            return _gameBoard.Players.Any(player => player.Hand.Count == 0);
        }

        private void AnnounceWinner()
        {
            var winner = _gameBoard.Players.FirstOrDefault(player => player.Hand.Count == 0);
            if (winner != null)
            {
                OnPlayerWinEvent(winner);

                OnGameEvent("📊 BILAN FINAL DES POINTS:");
                foreach (var player in _gameBoard.Players.OrderBy(p => p.Points))
                {
                    var status = player == winner ? "GAGNANT" : $"{player.Points} points";
                    OnGameEvent($"   {player}: {status}");
                }
            }
        }

        //Declencheurs d'evenements
        protected virtual void OnGameEvent(string message)
        {
            GameEvent?.Invoke(this, new GameEventArgs(message));
        }

        protected virtual void OnPlayerEvent(Player player)
        {
            PlayerEvent?.Invoke(this, new PlayerEventArgs(player));
        }

        protected virtual void OnPlayerWinEvent(Player player)
        {
            PlayerWinEvent?.Invoke(this, new PlayerEventArgs(player));
        }

        protected virtual void OnPlayerOneCardLeftEvent(Player player)
        {
            PlayerOneCardLeftEvent?.Invoke(this, new PlayerEventArgs(player));
        }
    }
}