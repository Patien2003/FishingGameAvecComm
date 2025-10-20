using FishingGame.Enums;
using FishingGame.Events;
using FishingGame.Models.Cards;
using FishingGame.Models.Game;
using FishingGame.Models.Players;
using FishingGame.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FishingGame
{
    class Program
    {
        private static GameLogger _logger;
        private static FishingGames _game;

        static async Task Main(string[] args)
        {
            try
            {
             
                    //DEMARRAGE DU JEU;
                    await RunGame();
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur critique: {ex.Message}");
                Console.WriteLine($"📋 Details: {ex.StackTrace}");
            }
            finally
            {
                Console.WriteLine("\n🎮 Appuyez sur une touche pour quitter...");
                Console.ReadKey();
            }
        }

    
        public static async Task RunGame()
        {
            DisplayWelcomeMessage();

            //Initialisation du logger
            _logger = new GameLogger
            {
                EnableConsoleOutput = true,
                EnableColors = true,
                EnableFileLogging = true
            };

            //Creation des joueurs
            var players = CreatePlayers();

            //Initialisation du jeu
            _game = new FishingGames(players);

            //MODIFICATION: Delai reduit meme en mode normal
            _game.GameDelayMs = 100;

            // Abonnement aux evenements du jeu
            SubscribeToGameEvents();

            //Demarrage de la partie
            await _game.StartGame();

            //Sauvegarde des logs et affichage du resume
            _logger.SaveLogs();
            _logger.DisplayGameSummary(_game);

            DisplayGoodbyeMessage();
        }

        static void DisplayWelcomeMessage()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===========================================");
            Console.WriteLine("🎮 JEU DE PECHE - IMPLEMENTATION C#");
            Console.WriteLine("=============================================");
            Console.ResetColor();
            Console.WriteLine("Règles du jeu : ");
            Console.WriteLine("• As (A) = Saute le prochain joueur");
            Console.WriteLine("• 2 = Prochain joueur pioche 2 cartes");
            Console.WriteLine("• 10 = Inverse la direction du jeu");
            Console.WriteLine("• Valet (J) = Change la couleur");
            Console.WriteLine("• Un joueur aleatoire utilise la strategie de minimisation des points");
            Console.WriteLine("• Notification quand un joueur n'a plus qu'une carte");
            Console.WriteLine("⭐ MODE RAPIDE: 3 cartes par joueur, delais reduits");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("CLIQUER SUR ENTER POUR LANCER");
            Console.ReadKey();
        }

        static List<Player> CreatePlayers()
        {
            var players = new List<Player>
            {
                new Player("Deborah", "Youssouf"),
                new Player("Ali", "Jack"),
                new Player("Awa", "Jean")
            };

            _logger?.Log($"👥 Creation de {players.Count} joueurs: {string.Join(", ", players)}", LogLevel.Info);
            return players;
        }

        static void SubscribeToGameEvents()
        {
            _game.GameEvent += (sender, e) =>
            {
                _logger.Log(e.Message, LogLevel.Info);
                DisplayGameState();

            };

            _game.PlayerEvent += (sender, e) =>
            {
                _logger.Log($"🎮 Tour de {e.Player} ({e.Player.Hand.Count} cartes)", LogLevel.Turn);
                DisplayPlayerTurn(e.Player);
            };

            _game.CardPlayedEvent += (sender, e) =>
            {
                var effectInfo = e.Effect != CardEffect.None
                    ? $" {e.Effect.GetEmoji()} {e.Effect.GetDescription()}"
                    : "";

                _logger.Log($"🎴 {e.Player} joue {e.Card} sur {(e.PreviousTopCard != null ? e.PreviousTopCard.ToString() : "vide")}{effectInfo}",
                    LogLevel.CardPlayed);

                if (e.HasSpecialEffect())
                {
                    _logger.LogSpecialEffect(e.Effect, $"{e.Player} a declenche un effet special");
                }
            };

            _game.PlayerOneCardLeftEvent += (sender, e) =>
            {
                _logger.Log($"⚠️ ALERTE: {e.Player} n'a plus qu'une carte!", LogLevel.Warning);
                Console.Beep(800, 300);
            };

            _game.PlayerWinEvent += (sender, e) =>
            {
                _logger.Log($"🏆 {e.Player} A GAGNe LA PARTIE!", LogLevel.Winner);
                Console.Beep(1000, 500);
            };

            _logger.Log("✅ Abonnements aux evenements termines", LogLevel.Info);
        }

        static void DisplayGameState()
        {
            Console.WriteLine($"🔄 Tour en cours...");
        }

        static void DisplayPlayerTurn(Player player)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n|-{'-',-40}-|");
            Console.WriteLine($"| TOUR DE: {player,-28} |");
            Console.WriteLine($"| Cartes en main: {player.Hand.Count,-20} |");
            Console.WriteLine($"|_{'-',-40} _|");
            Console.ResetColor();

            if (player.Hand.Count <= 10)
            {
                Console.WriteLine($" Main: {string.Join(", ", player.Hand)}");
            }
        }

        static void DisplayGoodbyeMessage()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n=============================================");
            Console.WriteLine("🎉 MERCI D'AVOIR JOUE AU JEU DE PECHE !");
            Console.WriteLine("==============================================");
            Console.ResetColor();
        }
    }
    public class Application
    {
        public static async Task RunAsync(string[] args)
        {
            await Program.RunGame();
        }
    }
}