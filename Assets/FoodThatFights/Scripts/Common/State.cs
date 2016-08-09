using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

public class State
{
	public static string url;
	public static string gameCode;

	public static bool teams = false;
	public static int stock = 3;
	public static int time = 0;
	public static GameMode mode = GameMode.Deathmatch;
	public static int damageRatio = 100;
	public static bool condiments = true;
	public static LevelSelection levelSelection = LevelSelection.HOST_PICKS;

	public static Player lastLoser = null;
	public static Player lastWinner = null;

	public static Level level;

	public static Random rnd = new Random();

	public static Dictionary<String, Player> players = new Dictionary<string, Player>();
	public static Dictionary<String, Level> levels = new Dictionary<string, Level> ();


	public static float GetDamagePercent() {
		return ((float)damageRatio) / 100f;
	}


	static State() {
		levels.Add ("round", new Level ("Round Table", 0, "round"));
		levels.Add ("long", new Level ("Long Table", 1, "long"));
		levels.Add ("sink", new Level ("The Kitchen Sink", 2, "sink"));
		levels.Add ("fryer", new Level ("Deep Fried", 3, "fryer"));
		levels.Add ("pantry", new Level ("The Pantry", 4, "pantry"));

		levels.TryGetValue ("round", out level);
	}

	public static void Reset() {
		players = new Dictionary<string, Player>();
	}

	public enum GameMode {
		Deathmatch, CaptureTheBag, KingOfTheDill
	}

	public enum LevelSelection {
		ALL_PICK, HOST_PICKS, WINNER_PICKS, LOSER_PICKS, RANDOM
	}

	public static Player GetLevelPicker() {
		switch (levelSelection) {
		case LevelSelection.ALL_PICK:
			return null;
			break;

		case LevelSelection.HOST_PICKS:
			return GetHost ();
			break;

		case LevelSelection.LOSER_PICKS:
			if (lastLoser == null) {
				return GetHost ();
			} else {
				return players.ContainsKey (lastLoser.id) ? lastLoser : GetHost ();
			}
			break;

		case LevelSelection.WINNER_PICKS:
			if (lastWinner == null) {
				return GetHost ();
			} else {
				return players.ContainsKey (lastWinner.id) ? lastWinner : GetHost ();
			}
			break;

		case LevelSelection.RANDOM:
			return players.ElementAt (rnd.Next (0, players.Count)).Value;
		break;
		}

		return null;
	}

	public static Player GetHost() {
		foreach (Player p in players.Values) {
			if (p.host) {
				return p;
			}
		}
		return null;
	}
}
