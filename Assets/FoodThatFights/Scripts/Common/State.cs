using System;
using SocketIO;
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
	public static int gravity = 70;

	public static Player lastLoser = null;
	public static Player lastWinner = null;

	public static LevelInfo level;

	public static Random rnd = new Random();

	public static Dictionary<String, Player> players = new Dictionary<string, Player>();
	public static LevelConstructor levelConstructor;
	public static CharacterConstructor characterConstructor;

	public static bool displayFPS = false;
	public static bool displayHUD = true;


	public static float GetDamagePercent() {
		return ((float)damageRatio) / 100f;
	}

	public static void SetLevelConstructor(LevelConstructor c) {
		levelConstructor = c;
		if(levelConstructor.levels.Length > 0) {
			level = levelConstructor.levels[0];
		}
	}

	public static void SetCharacterConstructor(CharacterConstructor c) {
		characterConstructor = c;
	}

	public static void Reset() {
		players = new Dictionary<string, Player>();
	}

	public enum GameMode {
		Deathmatch, CaptureTheBag, KingOfTheDill, Race
	}

	public enum LevelSelection {
		ALL_PICK, HOST_PICKS, WINNER_PICKS, LOSER_PICKS, RANDOM
	}

	public static Player GetLevelPicker() {
		switch (levelSelection) {
		case LevelSelection.ALL_PICK:
			return null;

		case LevelSelection.HOST_PICKS:
			return GetHost ();

		case LevelSelection.LOSER_PICKS:
			if (lastLoser == null) {
				return GetHost ();
			} else {
				return players.ContainsKey (lastLoser.id) ? lastLoser : GetHost ();
			}

		case LevelSelection.WINNER_PICKS:
			if (lastWinner == null) {
				return GetHost ();
			} else {
				return players.ContainsKey (lastWinner.id) ? lastWinner : GetHost ();
			}

		case LevelSelection.RANDOM:
			return players.ElementAt (rnd.Next (0, players.Count)).Value;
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

	public static void DispatchLevelsAndCharacters(SocketIOComponent socket, string id) {
		// first do levels
		Dictionary<string, string> clearCommand = new Dictionary<string, string>();
		clearCommand["type"] = "CLEAR DATA";
		clearCommand["id"] = id;
		socket.Emit("WHISPER", new JSONObject(clearCommand));
		foreach(LevelInfo l in levelConstructor.levels) {
			Dictionary<string, string> data = new Dictionary<string, string>();
			data ["type"] = "NEW LEVEL";
			data ["name"] = l.niceName;
			data ["slug"] = l.slug;
			data ["id"] = id;
			socket.Emit ("WHISPER", new JSONObject (data));
		}

		// then chars
		foreach(CharacterInfo l in characterConstructor.characters) {
			Dictionary<string, string> data = new Dictionary<string, string>();
			data ["type"] = "NEW CHARACTER";
			data ["name"] = l.niceName;
			data ["food"] = l.food;
			data ["slug"] = l.slug;
			data ["id"] = id;
			socket.Emit ("WHISPER", new JSONObject (data));
		}
	}
}
