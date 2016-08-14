using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using SocketIO;
using System;
using System.Collections.Generic;

public class Menu : MonoBehaviour {

	public Canvas lobby;
	public Canvas levelSelect;
	public SocketIOComponent socket;

	public Text playerText;

	public Text url;
	public Text gamecode;

	public Dictionary<string, Player> players = State.players;

	public Text teamsText;
	public Text stockText;
	public Text modeText;
	public Text timeText;
	public Text damText;
	public Text condimentsText;
	public Text selectionText;
	public Text gravityText;

	public Text levelSelection;

	// Use this for initialization
	void Start () {
		levelSelect.gameObject.SetActive (false);
		lobby.gameObject.SetActive (true);

		url.text = State.url;
		gamecode.text = State.gameCode;

		// reconnect to socket
		socket.url = "ws://" + State.url + "/socket.io/?EIO=4&transport=websocket";
		socket.WakeUp ();
		socket.autoConnect = true;
		socket.Connect ();

		socket.On ("hello?", (SocketIOEvent e) => {
			Dictionary<string, string> data = new Dictionary<string, string>();
			data["code"] = State.gameCode;
			socket.Emit("hi, i was just here", new JSONObject(data));
		});
			
		// management events
		socket.On("ADD PLAYER", socketAddPlayer);
		socket.On("DEL PLAYER", socketDeletePlayer);
		socket.On("NAME PLAYER", socketNamePlayer);
		socket.On("CHAR PLAYER", socketCharPlayer);
		socket.On("COLOR PLAYER", socketUpdateColor);
		socket.On("OPTION", socketUpdateOptions);
		socket.On ("GOTO LEVEL", socketGotoLevel);
		socket.On ("GOTO CHAR", socketGotoChar);
		socket.On ("LEVEL SELECT", socketLevelSelect);
		socket.On ("START", socketStart);

		UpdateLevels ();
		UpdatePlayers ();
		UpdateOptions();
	}

	bool NoHost() {
		foreach (Player p in players.Values) {
			if (p.host) {
				return false;
			}
		}

		return true;
	}

	bool ValidName(string name) {
		if(name.Length < 1 || name.Length > 15) {
			return false;
		}

		foreach (Player p in players.Values) {
			if (p.name.Equals(name)) {
				return false;
			}
		}

		return true;
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void UpdateLevels() {
		string result = "";
		foreach (LevelInfo l in State.levelConstructor.levels) {
			if (l.slug == State.level.slug) {
				result += ">>> " + l.ToString () + " <<<";
			} else {
				result += l.ToString ();
			}

			result += "\n";
		}

		levelSelection.text = result;
	}

	void UpdatePlayers() {
		playerText.text = getPlayerText ();
	}

	string getPlayerText() {
		if (players.Count < 1) {
			return "None yet :(";
		}

		string result = "";
		if(!State.teams) {
			foreach(Player p in players.Values) {
				result += p.ToString () + "\t-\t";
			}
			result = result.Substring(0, result.Length - 2);
		} else {
			Dictionary<string, List<Player>> playersByTeam = new Dictionary<string, List<Player>>();
			foreach(Player p in players.Values) {
				string team = p.color.ToLower();
				if(!playersByTeam.ContainsKey(team)) {
					playersByTeam.Add(team, new List<Player>());
				}

				List<Player> playersOnTeam = null;
				playersByTeam.TryGetValue(team, out playersOnTeam);
				if(playersOnTeam != null) {
					playersOnTeam.Add(p);
				}
			}

			foreach(string team in playersByTeam.Keys) {
				result += "> " + team.ToUpper() + " TEAM: ";
				List<Player> playersOnTeam = null;
				playersByTeam.TryGetValue(team, out playersOnTeam);
				if(playersOnTeam != null) {
					foreach(Player p in playersOnTeam) {
						result += p.ToString () + "\t-\t";
					}
					result = result.Substring(0, result.Length - 2);
				}

				result += "\n";
			}
		}

		return result;
	}

	void UpdateOptions() {
		teamsText.text = "Teams: " + (State.teams ? "ON" : "OFF");
		stockText.text = "Stock: " + (State.stock < 1 ? "\u221E" : Convert.ToString(State.stock));
		switch(State.mode) {
		case State.GameMode.Deathmatch:
			modeText.text = "Mode: DM";
			break;

		case State.GameMode.CatchTheKetchup:
			modeText.text = "Mode: CTK";
			break;

		case State.GameMode.KingOfTheDill:
			modeText.text = "Mode: KotD";
			break;
		
		case State.GameMode.Race:
			modeText.text = "Mode: Race";
			break;
		}

		gravityText.text = "Grav: " + (State.gravity.ToString()) + "cm/s^2";

		timeText.text = "Time: " + (State.time < 1 ? "\u221E" : Convert.ToString(State.time));

		damText.text = "Dam. %: " + (State.damageRatio);

		condimentsText.text = "Mustard: " + (State.condiments ? "YUP" : "NOPE");

		switch(State.levelSelection) {
		case State.LevelSelection.ALL_PICK:
			selectionText.text = "Lvl Select: ALL PICK";
			break;

		case State.LevelSelection.HOST_PICKS:
			selectionText.text = "Lvl Select: HOST PICKS";
			break;

		case State.LevelSelection.WINNER_PICKS:
			selectionText.text = "Lvl Select: WINNER PICKS";
			break;

		case State.LevelSelection.LOSER_PICKS:
			selectionText.text = "Lvl Select: LOSER PICKS";
			break;

		case State.LevelSelection.RANDOM:
			selectionText.text = "Level Selection: RANDOM";
			break;
		}

		UpdatePlayers();
	}



	// socket handlers
	void socketAddPlayer(SocketIOEvent e) {
		Debug.Log("got ADD PLAYER: " + e.data);
		string id = e.data.GetField("id").ToString().Trim('"');
		string name = e.data.GetField("name").ToString().Trim('"');
		string color = e.data.GetField("color").ToString().Trim('"');

		if(NoHost()) {
			players.Add(id, new Player(name, id, true, color));
			Dictionary<string, string> data = new Dictionary<string, string>();
			data["type"] = "MAKE HOST";
			data["id"] = id;

			socket.Emit("WHISPER", new JSONObject(data));
			Debug.Log("MAKING HOST");
		} else {
			players.Add(id, new Player(name, id, false, color));
			Debug.Log("NOT making host");
		}

		State.DispatchLevelsAndCharacters(socket, id);
		UpdatePlayers ();
	}

	void socketUpdateColor(SocketIOEvent e) {
		Debug.Log("got COLOR PLAYER: " + e.data);
		string id = e.data.GetField("id").ToString().Trim('"');
		string color = e.data.GetField("color").ToString().Trim('"');
		players[id].color = color;

		UpdatePlayers();
	}
	

	void socketDeletePlayer(SocketIOEvent e) {
		Debug.Log("got DEL PLAYER: " + e.data);
		string id = e.data.GetField("id").ToString().Trim('"');
		players.Remove (id);

		UpdatePlayers ();
	}

	void socketNamePlayer(SocketIOEvent e) {
		Debug.Log("got NAME PLAYER: " + e.data);
		string id = e.data.GetField("id").ToString().Trim('"');
		string name = e.data.GetField("name").ToString().Trim('"');

		Dictionary<string, string> data = new Dictionary<string, string>();
		if(ValidName(name)) {
			players[id].name = name;
			data ["type"] = "NAME VALID";
			data["id"] = id;
			socket.Emit("WHISPER", new JSONObject(data));
		} else {
			data ["type"] = "NAME TAKEN";
			data ["id"] = id;
			socket.Emit("WHISPER", new JSONObject(data));
		}

		UpdatePlayers ();
	}

	void socketCharPlayer(SocketIOEvent e) {
		Debug.Log ("got CHAR PLAYER: " + e.data);
		string id = e.data.GetField ("id").ToString ().Trim ('"');
		string slug = e.data.GetField ("slug").ToString ().Trim ('"');

		if (players.ContainsKey (id)) {
			players [id].slug = slug;
		}

		UpdatePlayers ();
	}

	void socketStart(SocketIOEvent e) {
		Dictionary<string, string> data = new Dictionary<string, string>();
		data ["type"] = "GOTO";
		data ["screen"] = "controller";
		socket.Emit ("BROADCAST", new JSONObject (data));
		SceneManager.LoadScene ("ArenaScene");
	}

	void socketLevelSelect(SocketIOEvent e) {
		Debug.Log ("got LEVEL SELECT: " + e.data);
		string slug = e.data.GetField ("slug").ToString ().Trim ('"');

		State.level = State.levelConstructor.GetInfo(slug);
		Dictionary<string, string> data = new Dictionary<string, string>();
		data ["type"] = "UPDATE LEVEL";
		data ["name"] = State.level.ToString();
		data ["slug"] = State.level.slug;
		socket.Emit ("BROADCAST", new JSONObject(data));
		UpdateLevels ();
	}

	void socketUpdateOptions(SocketIOEvent e) {
		Debug.Log ("got OPTION: " + e.data);
		string option = e.data.GetField ("option").ToString ().Trim ('"');
		string value = e.data.GetField ("value").ToString ().Trim ('"');

		bool boolean;
		int integer = 0;
		Int32.TryParse(value, out integer);

		switch (option) {
		case "teams":
			boolean = value.Equals("true");
			State.teams = boolean;
			break;

		case "stock":
			State.stock = integer;
			break;

		case "time":
			State.time = integer;
			break;

		case "mode":
			switch (value) {
			case "dm":
				State.mode = State.GameMode.Deathmatch;
				break;

			case "ketch":
				State.mode = State.GameMode.CatchTheKetchup;
				break;

			case "koth":
				State.mode = State.GameMode.KingOfTheDill;
				break;
			
			case "race":
				State.mode = State.GameMode.Race;
				break;
			}

			break;

		case "damageRatio":
			State.damageRatio = integer;
			break;

		case "condiments":
			boolean = value.Equals("true");
			State.condiments = boolean;
			break;

		case "level":
			switch (value) {
			case "all":
				State.levelSelection = State.LevelSelection.ALL_PICK;
				break;

			case "host":
				State.levelSelection = State.LevelSelection.HOST_PICKS;
				break;

			case "winner":
				State.levelSelection = State.LevelSelection.WINNER_PICKS;
				break;

			case "loser":
				State.levelSelection = State.LevelSelection.LOSER_PICKS;
				break;

			case "random":
				State.levelSelection = State.LevelSelection.RANDOM;
				break;
			}
			break;
		
		case "gravity":
			State.gravity = integer;
			break;
		}

		UpdateOptions ();
	}

	void socketGotoLevel(SocketIOEvent e) {
		Debug.Log ("got GOTO LEVEL: " + e.data);

		Player picker = State.GetLevelPicker ();
		Dictionary<string, string> lvlSelect = new Dictionary<string, string>();
		Dictionary<string, string> controller = new Dictionary<string, string>();
		lvlSelect ["type"] = "GOTO";
		lvlSelect ["screen"] = "room-select";

		controller ["type"] = "GOTO";
		controller ["screen"] = "controller";

		if (picker == null) {
			// all pick
			socket.Emit("BROADCAST", new JSONObject(lvlSelect));
		} else {
			lvlSelect ["id"] = picker.id;
			socket.Emit("WHISPER", new JSONObject(lvlSelect));
			foreach (Player p in players.Values) {
				if (p.id != picker.id) {
					controller ["id"] = p.id;
					socket.Emit("WHISPER", new JSONObject(controller));
				}
			}
		}

		levelSelect.gameObject.SetActive (true);
		lobby.gameObject.SetActive (false);
	}

	void socketGotoChar(SocketIOEvent e) {
		Debug.Log ("got GOTO CHAR: " + e.data);
		Dictionary<string, string> data = new Dictionary<string, string>();
		data ["type"] = "GOTO";
		data ["screen"] = "character-select";
		socket.Emit ("BROADCAST", new JSONObject (data));
		lobby.gameObject.SetActive (true);
		levelSelect.gameObject.SetActive (false);
	}
}
