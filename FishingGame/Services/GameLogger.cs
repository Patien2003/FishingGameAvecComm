using FishingGame.Enums;
using FishingGame.Events;
using FishingGame.Models.Cards;
using FishingGame.Models.Game;
using FishingGame.Models.Players;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FishingGame.Services
{

    //Service de logging pour le jeu de peche
    public class GameLogger
    {
        private readonly List<string> _logEntries;
        private readonly string _logFilePath;
        public bool EnableConsoleOutput { get; set; } = true;
        public bool EnableFileLogging { get; set; } = true;
        public bool EnableColors { get; set; } = true;
        private int _turnCount;
        public GameLogger(string logFilePath = null)
        {
            _logEntries = new List<string>();
            _logFilePath = logFilePath ?? $"fishing_game_{DateTime.Now:yyyyMMdd_HHmmss}.log";
        }

        //Abonne le logger aux evenements du jeu
        public void SubscribeToGameEvents(FishingGames game)
        {
            game.GameEvent += OnGameEvent;
            game.PlayerEvent += OnPlayerEvent;
            game.PlayerWinEvent += OnPlayerWinEvent;
            game.PlayerOneCardLeftEvent += OnPlayerOneCardLeftEvent;
            game.CardPlayedEvent += OnCardPlayedEvent;
        }

       
        //Log un message generique
        public void Log(string message, LogLevel level = LogLevel.Info)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var logEntry = $"[{timestamp}] [{level}] {message}";

            _logEntries.Add(logEntry);

            if (EnableConsoleOutput)
            {
                WriteToConsole(logEntry, level);
            }

            if (EnableFileLogging)
            {
                WriteToFile(logEntry);
            }
        }


        //Log le debut d'une partie
        public void LogGameStart(List<Player> players)
        {
            Log(" DeBUT DE LA PARTIE DE PeCHE", LogLevel.Important);
            Log($" Joueurs participants: {string.Join(", ", players.Select(p => p.ToString()))}");
            Log($" Nombre total de joueurs: {players.Count}");
        }

     
        //Log la distribution des cartes
        public void LogCardDistribution(List<Player> players, int cardsPerPlayer)
        {
            Log($" DISTRIBUTION DES CARTES - {cardsPerPlayer} cartes par joueur", LogLevel.Info);

            foreach (var player in players)
            {
                Log($"   {player}: {player.Hand.Count} cartes en main");
            }
        }


        //Log un tour de jeu

        public void LogPlayerTurn(Player player, int turnNumber)
        {
            Log($"🎯 TOUR {turnNumber} - {player} ({player.Hand.Count} cartes)", LogLevel.Turn);
            Log($"   Main: {string.Join(", ", player.Hand)}");
        }

        //Log une carte jouee
        public void LogCardPlayed(Player player, Card card, Card topCard)
        {
            var effect = card.Value.GetEffect();
            var effectInfo = effect != CardEffect.None ? $" {effect.GetEmoji()} {effect.GetDescription()}" : "";

            Log($"🎴 {player} joue {card} sur {topCard}{effectInfo}", LogLevel.CardPlayed);
        }

        //Log une pioche
        public void LogCardDrawn(Player player, Card? card = null)
        {
            if (card != null)
            {
                Log($"📥 {player} pioche {card}", LogLevel.Info);
            }
            else
            {
                Log($"📥 {player} pioche une carte", LogLevel.Info);
            }
        }

        //Log un effet special
        public void LogSpecialEffect(CardEffect effect, string details)
        {
            Log($"{effect.GetEmoji()} EFFET: {effect.GetDescription()} - {details}", LogLevel.Special);
        }

        //Log la fin de partie
        public void LogGameEnd(Player winner, List<Player> players)
        {
            Log("🏁 FIN DE LA PARTIE", LogLevel.Important);
            Log($"🏆 VAINQUEUR: {winner}", LogLevel.Winner);

            Log("📊 BILAN DES POINTS:", LogLevel.Info);
            foreach (var player in players.OrderByDescending(p => p.Points))
            {
                var status = player == winner ? "GAGNANT" : $"{player.Points} points";
                Log($"   {player}: {status}");
            }
        }

        //Sauvegarde les logs dans un fichier
        public void SaveLogs()
        {
            if (!EnableFileLogging) return;

            try
            {
                File.WriteAllLines(_logFilePath, _logEntries);
                Log($"💾 Logs sauvegardes dans: {_logFilePath}", LogLevel.Info);
            }
            catch (Exception ex)
            {
                WriteToConsole($"❌ Erreur lors de la sauvegarde des logs: {ex.Message}", LogLevel.Error);
            }
        }

        //Affiche un resume de la partie
        public void DisplayGameSummary(FishingGames game)
        {
            Log("📈 ReSUMe DE LA PARTIE", LogLevel.Important);
            Log($"🃏 Nombre de tours joues: {game.TurnCount}");
            Log($"🎴 Cartes jouees: {_logEntries.Count(entry => entry.Contains("joue"))}");
            Log($"📥 Pioches: {_logEntries.Count(entry => entry.Contains("pioche"))}");
           
        }

        //Methodes privees
        private void WriteToConsole(string message, LogLevel level)
        {
            if (EnableColors)
            {
                var originalColor = Console.ForegroundColor;
                Console.ForegroundColor = GetConsoleColor(level);
                Console.WriteLine(message);
                Console.ForegroundColor = originalColor;
            }
            else
            {
                Console.WriteLine(message);
            }
        }

        private void WriteToFile(string message)
        {
            try
            {
                File.AppendAllText(_logFilePath, message + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur d'ecriture dans le fichier log: {ex.Message}");
            }
        }

        private ConsoleColor GetConsoleColor(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Error:
                    return ConsoleColor.Red;
                case LogLevel.Warning:
                    return ConsoleColor.Yellow;
                case LogLevel.Important:
                    return ConsoleColor.Cyan;
                case LogLevel.Winner:
                    return ConsoleColor.Green;
                case LogLevel.Turn:
                    return ConsoleColor.Magenta;
                case LogLevel.CardPlayed:
                    return ConsoleColor.Blue;
                case LogLevel.Special:
                    return ConsoleColor.Yellow;
                default:
                    return ConsoleColor.White;
            }
        }


        //Gestionnaires d'evenements
        private void OnGameEvent(object sender, GameEventArgs e)
        {
            Log(e.Message, LogLevel.Info);
        }

        private void OnPlayerEvent(object sender, PlayerEventArgs e)
        {
            _turnCount++;
            Log($"🎮 Tour {_turnCount} - {e.Player} ({e.Player.Hand.Count} cartes)", LogLevel.Turn);
        }

        private void OnPlayerWinEvent(object sender, PlayerEventArgs e)
        {
            Log($"🏆 {e.Player} A GAGNe LA PARTIE!", LogLevel.Winner);
        }

        private void OnPlayerOneCardLeftEvent(object sender, PlayerEventArgs e)
        {
            Log($"⚠️ ALERTE: {e.Player} n'a plus qu'une carte!", LogLevel.Warning);
        }

        private void OnCardPlayedEvent(object sender, CardPlayedEventArgs e)
        {
            Log($"🎴 {e.Player} joue {e.Card}", LogLevel.CardPlayed);
        }
    }

    //Niveaux de log
    public enum LogLevel
    {
        Info,
        Warning,
        Error,
        Important,
        Winner,
        Turn,
        CardPlayed,
        Special
    }
}