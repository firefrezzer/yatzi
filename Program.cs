using System;
using System.Linq;

namespace yatzi
{
    internal class Program
    {
        static readonly string[] Categories =
        {
            "1'ere", "2'ere", "3'ere", "4'ere", "5'ere", "6'ere",
            "3 ens", "4 ens", "Fuldt hus", "Lille straight", "Stor straight",
            "Chance", "Yatzy"
        };

        static void Main()
        {
            const int diceCount = 5;
            const int players = 2;
            int maxTurns = Categories.Length;

            int[,] scoreCards = new int[players, Categories.Length];
            for (int p = 0; p < players; p++)
                for (int c = 0; c < Categories.Length; c++)
                    scoreCards[p, c] = -1; 

            Random rnd = new Random();

            // Spilrunder
            for (int turn = 1; turn <= maxTurns; turn++)
            {
                for (int player = 0; player < players; player++)
                {
                    Console.Clear();
                    Console.WriteLine($"Runde {turn}/{maxTurns} — Spiller {player + 1}");

                    int[] dice = new int[diceCount];
                    bool[] keep = new bool[diceCount];
                    int rolls = 0;

                    
                    while (rolls < 3)
                    {
                        for (int i = 0; i < diceCount; i++)
                            if (!keep[i])
                                dice[i] = rnd.Next(1, 7);

                        rolls++;
                        Console.WriteLine($"Kast {rolls}/3:");
                        PrintDice(dice, keep);

                        if (rolls == 3) break;

                        Console.Write("Hold/Frigiv terninger (fx 1 3 5) eller Enter for at kaste alle: ");
                        string? input = Console.ReadLine();
                        input = input?.Trim() ?? string.Empty;
                        if (!string.IsNullOrEmpty(input))
                        {
                            string[] parts = input.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var p in parts)
                            {
                                if (int.TryParse(p, out int idx) && idx >= 1 && idx <= diceCount)
                                    keep[idx - 1] = !keep[idx - 1];
                            }
                        }
                        Console.WriteLine();
                    }

                    Console.WriteLine("\nEndeligt kast:");
                    PrintDice(dice, keep);

                    Console.WriteLine("\nScorekort:");
                    PrintScoreCard(scoreCards, player);

                    int cat = -1;
                    while (true)
                    {
                        Console.WriteLine("\nVælg kategori (nummer):");
                        for (int i = 0; i < Categories.Length; i++)
                        {
                            string status = scoreCards[player, i] >= 0 ? $"(fyldt: {scoreCards[player, i]})" : "";
                            Console.WriteLine($"{i + 1}. {Categories[i]} {status}");
                        }

                        Console.Write("Kategori: ");
                        string? sel = Console.ReadLine();
                        sel = sel ?? string.Empty;
                        if (int.TryParse(sel, out int selIdx) && selIdx >= 1 && selIdx <= Categories.Length)
                        {
                            if (scoreCards[player, selIdx - 1] == -1)
                            {
                                cat = selIdx - 1;
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Kategori allerede udfyldt. Vælg en anden.");
                            }
                        }
                    }

                    int points = CalculateScoreForCategory(dice, cat);
                    scoreCards[player, cat] = points;
                    Console.WriteLine($"\nSpiller {player + 1} fik {points} point i '{Categories[cat]}'. Tryk Enter...");
                    Console.ReadLine();
                }
            }

            Console.Clear();
            Console.WriteLine("Spillet er slut!\n");
            for (int p = 0; p < players; p++)
            {
                Console.WriteLine($"Spiller {p + 1}: {scoreCards.Cast<int>().Skip(p * Categories.Length).Take(Categories.Length).Sum()} point");
            }
            Console.WriteLine("\nTryk Enter for at afslutte.");
            Console.ReadLine();
        }

        static void PrintDice(int[] dice, bool[] keep)
        {
            for (int i = 0; i < dice.Length; i++)
            {
                string held = keep[i] ? "*" : " ";
                Console.Write($"[{dice[i]}]{held} ");
            }
            Console.WriteLine();
        }

        static void PrintScoreCard(int[,] scoreCards, int player)
        {
            for (int i = 0; i < Categories.Length; i++)
            {
                string val = scoreCards[player, i] >= 0 ? scoreCards[player, i].ToString() : "-";
                Console.WriteLine($"{Categories[i]}: {val}");
            }
        }

        static int CalculateScoreForCategory(int[] dice, int category)
        {
            var counts = dice.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
            switch (category)
            {
                case 0: return dice.Where(d => d == 1).Sum();
                case 1: return dice.Where(d => d == 2).Sum();
                case 2: return dice.Where(d => d == 3).Sum();
                case 3: return dice.Where(d => d == 4).Sum();
                case 4: return dice.Where(d => d == 5).Sum();
                case 5: return dice.Where(d => d == 6).Sum();
                case 6: return counts.Any(c => c.Value >= 3) ? dice.Sum() : 0;
                case 7: return counts.Any(c => c.Value >= 4) ? dice.Sum() : 0;
                case 8: return counts.Count == 2 && counts.Any(c => c.Value == 3) ? dice.Sum() : 0;
                case 9: return dice.OrderBy(x => x).SequenceEqual(new[] { 1, 2, 3, 4, 5 }) ? 15 : 0;
                case 10: return dice.OrderBy(x => x).SequenceEqual(new[] { 2, 3, 4, 5, 6 }) ? 20 : 0;
                case 11: return dice.Sum();
                case 12: return counts.Any(c => c.Value == 5) ? 50 : 0;
                default: return 0;
            }
        }
    }
}
