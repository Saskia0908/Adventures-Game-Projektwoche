using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Schattenhaus
{
	class Spieler
	{
		public string SpielerName { get; set; }
		public string Figur { get; set; }
		public int Punkte { get; set; } = 0;
		public int Stockwerk { get; set; } = 0;
		public ConsoleColor Farbe { get; set; }
		public bool HintVerfuegbar { get; set; }
		public int FehltrittIgnoriert { get; set; }

		public Spieler(string name, string figur, ConsoleColor farbe)
		{
			SpielerName = name;
			Figur = figur;
			Farbe = farbe;
			HintVerfuegbar = (figur == "Detektiv");
			FehltrittIgnoriert = (figur == "Forscher") ? 1 : 0;
			if (figur == "Krieger") Punkte = 1;
		}
	}

	class Raum
	{
		public int Index { get; set; }
		public string Name { get; set; }
		public string Beschreibung { get; set; }
		public List<KeyValuePair<string, int>> Optionen { get; set; } = new List<KeyValuePair<string, int>>();
		public int BesteOptionIndex { get; set; } = 0;

		public Raum(int idx, string name, string beschreibung)
		{
			Index = idx;
			Name = name;
			Beschreibung = beschreibung;
		}

		public void AddOption(string text, int zielStockwerk, bool isBest = false)
		{
			Optionen.Add(new KeyValuePair<string, int>(text, zielStockwerk));
			if (isBest) BesteOptionIndex = Optionen.Count - 1;
		}
	}

	static class TicTacToe
	{
		public static int Play(Spieler player)
		{
			char[] board = Enumerable.Repeat(' ', 9).ToArray();
			bool playerTurn = true;
			SoundMove();

			while (true)
			{
				DrawBoard(board);

				if (IsWin(board, 'X'))
				{
					WinSound();
					Console.WriteLine("\nDu hast gewonnen! +2 Schattenkristalle.");
					ShowSkullWin();
					return 2;
				}
				if (IsWin(board, 'O'))
				{
					LoseSound();
					Console.WriteLine("\nDer Hausgeist hat gewonnen. Keine Punkte.");
					ShowSkullLose();
					return 0;
				}
				if (IsFull(board))
				{
					DrawSound();
					Console.WriteLine("\nUnentschieden. +1 Schattenkristall.");
					return 1;
				}

				if (playerTurn)
				{
					Console.Write("\nDein Zug (1-9) oder 'q' abbrechen: ");
					string inp = Console.ReadLine()?.Trim();
					if (string.IsNullOrEmpty(inp)) continue;
					if (inp.ToLower() == "q")
					{
						Console.WriteLine("Du hast das Minispiel abgebrochen.");
						return 0;
					}
					if (!int.TryParse(inp, out int pos) || pos < 1 || pos > 9)
					{
						Console.WriteLine("Ungültige Eingabe. 1-9 eingeben.");
						continue;
					}
					int idx = pos - 1;
					if (board[idx] != ' ')
					{
						Console.WriteLine("Feld besetzt. Anderes Feld wählen.");
						continue;
					}
					board[idx] = 'X';
					MoveSound();
					playerTurn = false;
				}
				else
				{
					Console.WriteLine("\nHausgeist macht seinen Zug...");
					Thread.Sleep(600);
					int aiMove = ComputeBestMove(board);
					board[aiMove] = 'O';
					MoveSound();
					playerTurn = true;
				}
			}
		}

		private static void DrawBoard(char[] b)
		{
			Console.Clear();
			Console.WriteLine("Tic-Tac-Toe (X = Du, O = Hausgeist)\n");
			Console.WriteLine($" {CharFor(b[0])} | {CharFor(b[1])} | {CharFor(b[2])} ");
			Console.WriteLine("---+---+---");
			Console.WriteLine($" {CharFor(b[3])} | {CharFor(b[4])} | {CharFor(b[5])} ");
			Console.WriteLine("---+---+---");
			Console.WriteLine($" {CharFor(b[6])} | {CharFor(b[7])} | {CharFor(b[8])} ");
			Console.WriteLine("\nNummerierung: 1 2 3 4 5 6 7 8 9");
		}
		private static char CharFor(char c) => c == ' ' ? '_' : c;

		private static bool IsWin(char[] b, char p)
		{
			int[][] lines = new int[][]
			{
				new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8},
				new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8},
				new[] {0,4,8}, new[] {2,4,6}
			};
			foreach (var l in lines)
			{
				if (b[l[0]] == p && b[l[1]] == p && b[l[2]] == p) return true;
			}
			return false;
		}

		private static bool IsFull(char[] b)
		{
			foreach (var c in b) if (c == ' ') return false;
			return true;
		}

		private static int ComputeBestMove(char[] b)
		{
			int m = FindWinningMove(b, 'O');
			if (m >= 0) return m;

			m = FindWinningMove(b, 'X');
			if (m >= 0) return m;

			if (b[4] == ' ') return 4;

			var rnd = new Random();
			var corners = new List<int>();
			foreach (var i in new int[] { 0, 2, 6, 8 }) if (b[i] == ' ') corners.Add(i);
			if (corners.Count > 0) return corners[rnd.Next(corners.Count)];

			var frees = new List<int>();
			for (int i = 0; i < 9; i++) if (b[i] == ' ') frees.Add(i);
			return frees[rnd.Next(frees.Count)];
		}
		private static int FindWinningMove(char[] b, char p)
		{
			int[][] lines = new int[][]
			{
				new[] {0,1,2}, new[] {3,4,5}, new[] {6,7,8},
				new[] {0,3,6}, new[] {1,4,7}, new[] {2,5,8},
				new[] {0,4,8}, new[] {2,4,6}
			};

			foreach (var line in lines)
			{
				char a = b[line[0]];
				char c = b[line[1]];
				char d = b[line[2]];
				int countP = 0;
				int countEmpty = 0;
				int emptyIndex = -1;
				if (a == p) countP++; else if (a == ' ') { countEmpty++; emptyIndex = line[0]; }
				if (c == p) countP++; else if (c == ' ') { countEmpty++; emptyIndex = line[1]; }
				if (d == p) countP++; else if (d == ' ') { countEmpty++; emptyIndex = line[2]; }

				if (countP == 2 && countEmpty == 1) return emptyIndex;
			}
			return -1;
		}

		private static void MoveSound() { try { Console.Beep(800, 90); } catch { } }
		private static void SoundMove() { try { Console.Beep(1000, 70); } catch { } }
		private static void WinSound() { try { Console.Beep(1000, 120); Thread.Sleep(80); Console.Beep(1300, 120); } catch { } }
		private static void DrawSound() { try { Console.Beep(700, 120); } catch { } }
		private static void LoseSound() { try { Console.Beep(300, 160); } catch { } }

		private static void ShowSkullWin()
		{
			Console.WriteLine("\n   .-.\n  (o.o)\n   |=|\n  __|__\n /  |  \\\n|   |   |\n'---'---'");
		}
		private static void ShowSkullLose()
		{
			Console.WriteLine("\n   .-.\n  (x_x)\n   |=|\n  __|__\n /  |  \\\n|   |   |\n'---'---'");
		}
	}

	class GameManager
	{
		private List<Spieler> SpielerListe = new List<Spieler>();
		private List<Raum> Raeume = new List<Raum>();
		private Random rng = new Random();
		private int maxStockwerk = 7;

		public void Setup()
		{
			Console.Title = "Schattenhaus – Flucht ins Licht";
			Console.OutputEncoding = System.Text.Encoding.UTF8;
			ShowMainMenu();
		}

		private void ShowMainMenu()
		{
			while (true)
			{
				Console.Clear();
				Console.WriteLine("=== SCHATTENHAUS ===");
				Console.WriteLine("1 - Spiel starten");
				Console.WriteLine("2 - Kurzanleitung");
				Console.WriteLine("3 - Beenden");
				Console.Write("Wahl: ");
				string w = Console.ReadLine();
				if (w == "1")
				{
					StartPlayerSetup();
					break;
				}
				else if (w == "2")
				{
					ShowInstructions();
					Console.WriteLine("\nDrücke ENTER zurück zum Menü...");
					Console.ReadLine();
				}
				else if (w == "3")
				{
					Environment.Exit(0);
				}
			}
		}

		private void ShowInstructions()
		{
			Console.Clear();
			Console.WriteLine("Kurzanleitung:");
			Console.WriteLine("- Ziel: Vom Keller (0) bis zum Dachboden (7) gelangen.");
			Console.WriteLine("- An jedem Raum wählst du eine Option (Zahl). Richtige Entscheidungen führen nach oben.");
			Console.WriteLine("- In der 5. Etage (Raum mit Index 6) kannst du ein TicTacToe-Minispiel spielen, um Bonuspunkte zu gewinnen.");
			Console.WriteLine("- Figuren haben kleine Boni (Krieger, Detektiv, Forscher, Mechaniker).");
			Console.WriteLine("- Highscore wird am Ende angezeigt.");
		}

		private void StartPlayerSetup()
		{
			Console.Clear();
			Console.WriteLine("Spieler werden erstellt...\n");
			int spielerAnzahl = WähleSpielmodus();
			for (int i = 1; i <= spielerAnzahl; i++)
			{
				Console.WriteLine($"\n--- Spieler {i} erstellen ---");
				Spieler s = ErstelleSpieler(i);
				SpielerListe.Add(s);
				Console.WriteLine($"Spieler {i}: {s.SpielerName} als {s.Figur} erstellt.\n");
			}
			ErstelleRaeume();
			MischeOptionen();
		}

		private int WähleSpielmodus()
		{
			while (true)
			{
				Console.Write("Einzelspieler? (j) oder Mehrspieler? (n) : ");
				string w = Console.ReadLine()?.Trim().ToLower();
				if (w == "j" || w == "yes" || w == "y") return 1;
				if (w == "n" || w == "no")
				{
					while (true)
					{
						Console.Write("Anzahl Spieler (2-4): ");
						if (int.TryParse(Console.ReadLine(), out int anzahl) && anzahl >= 2 && anzahl <= 4)
							return anzahl;
						Console.WriteLine("Bitte 2-4 eingeben.");
					}
				}
				Console.WriteLine("Ungültige Eingabe. j = Einzelspieler, n = Mehrspieler");
			}
		}

		private Spieler ErstelleSpieler(int nummer)
		{
			Console.Write("Gib deinen Namen ein: ");
			string name = Console.ReadLine();
			if (string.IsNullOrWhiteSpace(name)) name = $"Spieler{nummer}";

			Console.WriteLine("\nWähle eine Figur:");
			Console.WriteLine("1 - Krieger (+1 Startpunkt)");
			Console.WriteLine("2 - Detektiv (1 Hinweis)");
			Console.WriteLine("3 - Forscher (1 Fehltritt ignorieren)");
			Console.WriteLine("4 - Mechaniker (30% Bonuspunkt)");

			int auswahl = 0;
			while (!int.TryParse(Console.ReadLine(), out auswahl) || auswahl < 1 || auswahl > 4)
				Console.Write("Bitte 1-4 eingeben: ");

			string figur;
			switch (auswahl)
			{
				case 1:
					figur = "Krieger";
					break;
				case 2:
					figur = "Detektiv";
					break;
				case 3:
					figur = "Forscher";
					break;
				case 4:
					figur = "Mechaniker";
					break;
				default:
					figur = "Wanderer";
					break;
			}

			ConsoleColor[] farben = new ConsoleColor[] { ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Green, ConsoleColor.Yellow };
			ConsoleColor farbe = farben[(nummer - 1) % farben.Length];

			return new Spieler(name, figur, farbe);
		}

		private void ErstelleRaeume()
		{
			Raeume.Clear();

			var r0 = new Raum(0, "Keller", "Ein dunkler, feuchter Keller. Eine knarrende Treppe führt nach oben.");
			r0.AddOption("Die Treppe hinauf", 1, true);
			r0.AddOption("Im Keller suchen", 0);
			r0.AddOption("Durch eine Seitentür schleichen", 0);
			Raeume.Add(r0);

			var r1 = new Raum(1, "Erdgeschoss", "Verstaubte Möbel blockieren teils den Weg.");
			r1.AddOption("Die Treppe nach oben", 2, true);
			r1.AddOption("Durch einen Nebenraum gehen", 0);
			r1.AddOption("Zurück in den Keller", 0);
			Raeume.Add(r1);

			var r2 = new Raum(2, "1. Etage", "Leise Schritte hallen nach oben.");
			r2.AddOption("Den Spuren folgen", 3, true);
			r2.AddOption("Einen Schrank durchsuchen", 1);
			r2.AddOption("An einer losen Diele ziehen", 0);
			Raeume.Add(r2);

			var r3 = new Raum(3, "2. Etage", "Das Holz knarrt. Eine Leiter führt weiter.");
			r3.AddOption("Die Leiter benutzen", 4, true);
			r3.AddOption("Durch einen Flur gehen", 2);
			r3.AddOption("In ein Nebenzimmer schauen", 1);
			Raeume.Add(r3);

			var r4 = new Raum(4, "3. Etage", "Die Porträts scheinen dich zu beobachten.");
			r4.AddOption("Haupttreppe hinauf", 5, true);
			r4.AddOption("Durch eine geheime Tür", 2);
			r4.AddOption("Durch ein Fenster steigen", 0);
			Raeume.Add(r4);

			var r5 = new Raum(5, "4. Etage", "Flüstern erfüllt die Luft.");
			r5.AddOption("Dem Flüstern folgen", 6, true);
			r5.AddOption("Dich verstecken", 3);
			r5.AddOption("Nach Hilfe rufen", 0);
			Raeume.Add(r5);

			var r6 = new Raum(6, "5. Etage", "Fast am Ziel. Alte Balken und ein schwaches Licht sind zu sehen.");
			r6.AddOption("Klettere über die Balken", 7, true);
			r6.AddOption("Einen Aufzugsschacht suchen", 4);
			r6.AddOption("Zurück zur 3. Etage", 3);
			Raeume.Add(r6);

			var r7 = new Raum(7, "Dachboden", "Du hast es geschafft. Ein warmes Licht erfüllt den Raum.");
			r7.AddOption("Zurück in die 5. Etage", 6);
			Raeume.Add(r7);
		}

		private void MischeOptionen()
		{
			foreach (var raum in Raeume)
			{
				var shuffled = raum.Optionen.OrderBy(o => rng.Next()).ToList();
				raum.Optionen = shuffled;
				raum.BesteOptionIndex = 0;
				for (int i = 0; i < raum.Optionen.Count; i++)
				{
					if (raum.Optionen[i].Value > raum.Index)
					{
						raum.BesteOptionIndex = i;
						break;
					}
				}
			}
		}

		public void Start()
		{
			Console.Clear();
			Console.WriteLine("Das Abenteuer beginnt...\n");
			Thread.Sleep(600);

			bool spielBeendet = false;

			while (!spielBeendet)
			{
				foreach (var sp in SpielerListe)
				{
					Console.Clear();
					Console.ForegroundColor = sp.Farbe;
					Console.WriteLine($"Spieler: {sp.SpielerName} ({sp.Figur})  |  Punkte: {sp.Punkte}  |  Stockwerk: {sp.Stockwerk}");
					Console.ResetColor();

					Raum aktuell = Raeume[sp.Stockwerk];
					Console.WriteLine($"\n== {aktuell.Name} ==");
					Console.WriteLine(aktuell.Beschreibung + "\n");

					if (aktuell.Index == 6)
					{
						Console.Write("Möchtest du ein Tic-Tac-Toe-Minispiel spielen, um Bonuspunkte zu gewinnen? (j/n): ");
						string playMini = Console.ReadLine()?.Trim().ToLower();
						if (playMini == "j" || playMini == "y")
						{
							int reward = TicTacToe.Play(sp);
							if (reward > 0)
							{
								sp.Punkte += reward;
								Console.WriteLine($"\nDu erhältst {reward} Bonus-Punkte! (Drücke ENTER zum Fortfahren)");
							}
							else
							{
								Console.WriteLine("\nKeine Bonus-Punkte. (Drücke ENTER zum Fortfahren)");
							}
							Console.ReadLine();
						}
					}

					if (sp.Figur == "Detektiv" && sp.HintVerfuegbar)
					{
						Console.Write("Hinweis benutzen? (y/n): ");
						string w = Console.ReadLine()?.Trim().ToLower();
						if (w == "y" || w == "j")
						{
							Console.ForegroundColor = ConsoleColor.DarkGray;
							Console.WriteLine($"Hinweis: Option {aktuell.BesteOptionIndex + 1} könnte die richtige sein.");
							Console.ResetColor();
							sp.HintVerfuegbar = false;
						}
					}

					Console.WriteLine("\nOptionen:");
					for (int i = 0; i < aktuell.Optionen.Count; i++)
						Console.WriteLine($"{i + 1} - {aktuell.Optionen[i].Key}");

					int auswahl = -1;
					while (true)
					{
						Console.Write("\nWähle eine Option: ");
						if (int.TryParse(Console.ReadLine(), out auswahl) &&
							auswahl >= 1 && auswahl <= aktuell.Optionen.Count)
							break;

						Console.WriteLine("Ungültige Eingabe.");
					}

					int ziel = aktuell.Optionen[auswahl - 1].Value;
					bool istRichtig = ziel > sp.Stockwerk;

					if (istRichtig)
					{
						sp.Punkte++;
						if (sp.Figur == "Mechaniker" && rng.Next(100) < 30)
						{
							sp.Punkte++;
							Console.ForegroundColor = ConsoleColor.Green;
							Console.WriteLine("\nMechaniker-Bonus! Du findest einen zusätzlichen Kristall.");
							Console.ResetColor();
						}
						sp.Stockwerk = ziel;
						Console.ForegroundColor = ConsoleColor.Green;
						Console.WriteLine("\nRichtige Wahl! Du steigst eine Etage höher.");
						Console.ResetColor();
					}
					else
					{
						if (sp.Figur == "Forscher" && sp.FehltrittIgnoriert > 0)
						{
							sp.FehltrittIgnoriert--;
							Console.ForegroundColor = ConsoleColor.Yellow;
							Console.WriteLine("\nFehltritt, aber dein Forscherinstinkt rettet dich!");
							Console.ResetColor();
						}
						else
						{
							Console.ForegroundColor = ConsoleColor.Red;
							Console.WriteLine("\nFalsche Wahl! Du fällst zurück.");
							Console.ResetColor();
							sp.Stockwerk = Math.Max(0, ziel);
						}
					}

					Console.WriteLine("\nENTER zum Fortfahren...");
					Console.ReadLine();

					if (sp.Stockwerk >= maxStockwerk)
					{
						Console.Clear();

						ShowFireworks(bursts: 12, sparkCount: 14, frameDelay: 90);

						Console.ForegroundColor = sp.Farbe;
						Console.WriteLine($"*** {sp.SpielerName} hat den Dachboden erreicht! ***\n");
						Console.ResetColor();

						ZeigeMuenze();

						Console.WriteLine($"\n{sp.SpielerName} gewinnt das Spiel!");
						spielBeendet = true;
						break;
					}
				}
			}

			Console.WriteLine("\n--- Highscore ---");
			var sorted = SpielerListe.OrderByDescending(s => s.Punkte).ToList();
			for (int i = 0; i < sorted.Count; i++)
			{
				var p = sorted[i];
				Console.ForegroundColor = p.Farbe;
				Console.WriteLine($"{i + 1}. {p.SpielerName} ({p.Figur}) - {p.Punkte} Punkte - Stockwerk: {p.Stockwerk}");
				Console.ResetColor();
			}

			Console.WriteLine("\nDanke fürs Spielen! ENTER zum Beenden.");
			Console.ReadLine();
		}

		private void ZeigeMuenze()
		{
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine("        .----------------.");
			Console.WriteLine("     .-'                  '-.");
			Console.WriteLine("   .'      ●  O L D   ●      '.");
			Console.WriteLine("  /      .----------------.      \\");
			Console.WriteLine(" |     .'                  '.     |");
			Console.WriteLine(" |    |   (   •      •   )   |    |");
			Console.WriteLine(" |    |         ----         |    |");
			Console.WriteLine("  \\     '.                .'     /");
			Console.WriteLine("   '.      '------------'      .'");
			Console.WriteLine("     '-.                  .-'");
			Console.WriteLine("        '----------------'");
			Console.ResetColor();
		}

		private void ShowFireworks(int bursts = 12, int sparkCount = 14, int frameDelay = 90)
		{
			int w = Math.Max(40, Console.WindowWidth);
			int h = Math.Max(20, Console.WindowHeight);
			var rnd = new Random();

			ConsoleColor[] colors = new ConsoleColor[]
			{
				ConsoleColor.Yellow, ConsoleColor.Red, ConsoleColor.Magenta,
				ConsoleColor.Cyan, ConsoleColor.Green, ConsoleColor.White
			};

			int centerX = w / 2;
			int minY = 2;
			int maxY = Math.Max(6, h / 3);

			for (int b = 0; b < bursts; b++)
			{
				int burstX = Math.Min(w - 4, Math.Max(4, centerX + rnd.Next(-15, 16)));
				int burstY = rnd.Next(minY, maxY);

				var sparks = new List<Tuple<int, int, ConsoleColor, char>>();
				for (int s = 0; s < sparkCount; s++)
				{
					double angle = rnd.NextDouble() * Math.PI * 2.0;
					double radius = 1.0 + rnd.NextDouble() * 6.0;
					int x = burstX + (int)Math.Round(Math.Cos(angle) * radius);
					int y = burstY + (int)Math.Round(Math.Sin(angle) * radius);

					if (x < 0) x = 0;
					if (x >= w) x = w - 1;
					if (y < 0) y = 0;
					if (y >= h) y = h - 1;

					var col = colors[rnd.Next(colors.Length)];
					char ch = rnd.Next(2) == 0 ? '*' : 'o';
					sparks.Add(Tuple.Create(x, y, col, ch));
				}

				foreach (var sp in sparks)
				{
					try
					{
						Console.SetCursorPosition(sp.Item1, sp.Item2);
						Console.ForegroundColor = sp.Item3;
						Console.Write(sp.Item4);
					}
					catch { }
				}
				Console.ResetColor();
				Thread.Sleep(frameDelay);

				foreach (var sp in sparks)
				{
					try
					{
						Console.SetCursorPosition(sp.Item1, sp.Item2);
						Console.ForegroundColor = ConsoleColor.White;
						Console.Write('+');
					}
					catch { }
				}
				Console.ResetColor();
				Thread.Sleep(frameDelay / 2);

				foreach (var sp in sparks)
				{
					try
					{
						Console.SetCursorPosition(sp.Item1, sp.Item2);
						Console.Write(' ');
					}
					catch { }
				}

				Thread.Sleep(60);
			}
		}
	}

	class Program
	{
		static void Main(string[] args)
		{
			GameManager gm = new GameManager();
			gm.Setup();
			gm.Start();
		}
	}
}

