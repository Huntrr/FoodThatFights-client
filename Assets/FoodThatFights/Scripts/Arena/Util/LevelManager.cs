using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class LevelManager : MonoBehaviour
{
	public LevelLoader levelLoader;
	public CharacterLoader charLoader;
	private CondimentLoader condLoader;
	public GameObject Target;

	public Text winnerText;
	public Text timeText;

	private GameObject stage;
	private Camera theCamera;
	private Camera mainCamera;

	private float timeRemaining;

	public EscapeLobby el;

	private bool gameOver = false;

	public GameObject ketchup;
	public GameObject raceEnd;
	public GameObject pickle;

	public GameMode gameMode;

	void Start () {
		mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();

		State.lastLoser = null;
		State.lastWinner = null;


		// spawn level
		stage = (GameObject)Instantiate (levelLoader.Load(State.level.slug));
		Time.timeScale = 1f;
		Physics.gravity = Vector3.down * State.gravity;

		condLoader = stage.GetComponent<CondimentLoader>();

		if (State.condiments) {
			condLoader.SpawnCondiments ();
		}

		// set the camera
		theCamera = GameObject.FindGameObjectWithTag ("Camera").GetComponent<Camera>();
		mainCamera.enabled = false;
		theCamera.enabled = true;

		switch(State.mode) {
			case State.GameMode.CatchTheKetchup:
				gameMode = new KetchupCatcher(this, ketchup);
				break;

			case State.GameMode.KingOfTheDill:
				gameMode = new KingOfTheDill(this, pickle);
				break;

			case State.GameMode.Race:
				gameMode = new Race(this, raceEnd);
				break;
			
			case State.GameMode.Deathmatch:
				gameMode = new Deathmatch(this);
				break;
				
			default:
				gameMode = new GameMode(this);
				break;
		}

		// instantiate players
		StartCoroutine(SpawnPlayers());

		timeRemaining = 60f * State.time;

		winnerText.enabled = false;
	}

	public LevelInfo GetLevelInfo() {
		if(stage != null) {
			return stage.GetComponent<LevelInfo>();
		}

		return null;
	}

	IEnumerator SpawnPlayers() {
		yield return new WaitForSeconds(0.3f);

		foreach (Player p in State.players.Values) {
			SpawnPlayer(p, true);
			yield return new WaitForSeconds(.75f);
		}

		gameMode.AllCharactersLoaded();
		timeRemaining = 60f * State.time;
	}

	public void SpawnPlayer(Player p, bool resetStats = true) {
			p.stamina = 100;
			p.maxStamina = 100;

			if(resetStats) {
				p.lives = State.stock;
				p.SetScore(0);
			}

			GameObject go = (GameObject)Instantiate (charLoader.Load (p.slug));
			PlayerController pc = go.GetComponent<PlayerController> ();
			if (pc != null) {
				pc.SetPlayer (p);
				pc.SetCamera (theCamera);
			}
	}

	void Update() {
		gameMode.Update();

		if (Input.GetKeyDown(KeyCode.Space) && !gameOver)
		{
			if (Time.timeScale == 1)
			{
				Time.timeScale = 0;
			}
			else
			{
				Time.timeScale = 1;
			}
		}
			
		if (State.time > 0 || gameOver) {
			timeRemaining -= Time.deltaTime;

			if (timeRemaining <= 0) {
				EndGameForReal ();
			}
		} else {
			timeText.enabled = false;
		}
			
		UpdateGUI ();
	}

	void UpdateGUI() {
		if (gameOver) {
			int seconds = (int)timeRemaining;
			timeText.text = "Exiting to lobby in " + seconds.ToString () + " second" + (seconds == 1 ? "" : "s");
		} else if (State.time > 0) {
			int minutes = (int)(timeRemaining / 60);
			int seconds = (int)(timeRemaining - 60 * minutes);

			string s_minutes = minutes.ToString ();
			string s_seconds = seconds.ToString ();
			while (s_seconds.Length < 2) {
				s_seconds = "0" + s_seconds;
			}
			while (s_minutes.Length < 1) {
				s_minutes = "0" + s_minutes;
			}

			timeText.text = s_minutes + ":" + s_seconds;
		} 
	}

	public int PlayersLeft() {
		if(State.stock <= 0) {
			return State.players.Count;
		}

		int numPlayers = 0;
		foreach (Player p in State.players.Values) {
			if (p.lives > 0 || State.stock <= 0) {
				numPlayers++;
			}
		}

		return numPlayers;
	}

	public int TeamsLeft() {
		HashSet<string> teams = new HashSet<string>();
		foreach (Player p in State.players.Values) {
			if (p.lives > 0 || State.stock <= 0) {
				teams.Add(p.color);
			}
		}

		return teams.Count;
	}

	public void EndGameForReal() {
		if(gameOver) {
			el.Back();
		} else {
			EndGame();
		}
	}

	public void EndGame() {
		if (gameOver) {
			//
		} else {
			gameOver = true;
			timeText.enabled = true;
			winnerText.enabled = true;
			timeRemaining = 10f;

			List<Player> winners = GetWinners ();
			string winnerStr = "";
			HashSet<string> collapsedWinners = new HashSet<string>();
			foreach(Player p in winners) {
				collapsedWinners.Add(p.FormatAsWinner());
			}

			foreach(string s in collapsedWinners) {
				winnerStr = winnerStr + ", " + s;
			}

			if (winners.Count > 0) {
				winnerText.text = winnerStr.Substring(2) + " wins!";
			} else {
				winnerText.text = "Everyone lost!";
			}

			if(State.lastLoser == null) {
				State.lastLoser = GetLoser ();
			}

			if(winners != null && winners.Count > 0) {
				State.lastWinner = winners [0];
			}
		}
	}

	public List<Player> GetWinners() {
		List<Player> winners = new List<Player>();
		float highScore = float.NegativeInfinity;

		foreach (Player p in State.players.Values) {
			highScore = Math.Max (highScore, State.GetPlayerOrTeamScore(p));
		}

		foreach (Player p in State.players.Values) {
			if (p.lives > 0 || gameMode.COUNT_DEAD_PLAYER_SCORES || State.stock <= 0) {
				if (State.GetPlayerOrTeamScore(p) >= highScore) {
					winners.Add (p);
				}
			}
		}

		return winners;
	}

	public Player GetLoser() {
		Player loser = null;

		foreach (Player p in State.players.Values) {
			if (loser == null) {
				loser = p;
			} else {
				if (p.GetScore() < loser.GetScore()) {
					loser = p;
				}
			}
		}

		return loser;
	}
}

