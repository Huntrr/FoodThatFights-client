using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
	public LevelLoader levelLoader;
	public CharacterLoader charLoader;
	public CondimentLoader condLoader;
	public GameObject Target;

	public Text winnerText;
	public Text timeText;

	private GameObject stage;
	private GameObject[] spawns;
	private GameObject[] playerObjects;
	private Camera theCamera;
	private Camera mainCamera;

	private float timeRemaining;

	private GameObject ghost;
	private GameObject[] ghosts;

	public EscapeLobby el;

	private bool gameOver = false;

	void Start () {
		mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();

		State.lastLoser = null;
		State.lastWinner = null;


		// spawn level
		stage = (GameObject)Instantiate (levelLoader.Load(State.level.slug));

		if (spawns == null) {
			spawns = GameObject.FindGameObjectsWithTag ("Respawn");
		}

		if (State.condiments) {
			condLoader.SpawnCondiments ();
		}

		// set the camera
		theCamera = GameObject.FindGameObjectWithTag ("Camera").GetComponent<Camera>();
		mainCamera.enabled = false;
		theCamera.enabled = true;

		// instantiate players
		playerObjects = new GameObject [State.players.Count];
		int i = 0;
		foreach (Player p in State.players.Values) {
			p.stamina = 100;
			p.maxStamina = 100;
			p.lives = State.stock;
			p.score = 0;

			playerObjects [i] = (GameObject)Instantiate (charLoader.Load (p.slug));
			PlayerController pc = playerObjects [i].GetComponent<PlayerController> ();
			Debug.Log (pc);
			if (pc != null) {
				pc.SetPlayer (p);
				pc.SetCamera (theCamera);
				pc.SetLevelManager (this);
			}

			i++;
		}

		timeRemaining = 60f * State.time;

		winnerText.enabled = false;

		ghost = (GameObject)Instantiate (Target);
		Color c = ghost.GetComponent<Renderer> ().material.color;
		c.a = 0;
		ghost.GetComponent<Renderer> ().material.color = c;

		ghosts = new GameObject[playerObjects.Length];
		theCamera.GetComponent<UnityStandardAssets.Cameras.LookatTarget> ().SetTarget (ghost.transform);
		theCamera.GetComponent<UnityStandardAssets.Cameras.TargetFieldOfView> ().SetTarget (ghost.transform);

		for(i = 0; i < playerObjects.Length; i++) {
			ghosts [i] = (GameObject)Instantiate (Target);
			ghosts [i].transform.SetParent (ghost.transform);
			c = ghosts [i].GetComponent<Renderer> ().material.color;
			c.a = 0;
			ghosts [i].GetComponent<Renderer> ().material.color = c;
		}
	}

	void Update() {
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
				EndGame ();
			}
		} else {
			timeText.enabled = false;
		}

		Vector3 v = AveragePosition ();
		ghost.transform.position = v;

		for (int i = 0; i < playerObjects.Length; i++) {
			if (ghosts [i] != null) {
				if (!playerObjects [i].GetComponent<PlayerController> ().totallyWasted) {
					ghosts [i].transform.position = playerObjects [i].transform.position;
				} else {
					Destroy (ghosts [i]);
					ghosts [i] = null;
				}
			}
		}

		UpdateGUI ();
	}

	Vector3 AveragePosition() {
		Vector3 total = new Vector3 (0f, 0f, 0f);

		for (int i = 0; i < playerObjects.Length; i++) {
			if (ghosts[i] != null && !playerObjects [i].GetComponent<PlayerController> ().totallyWasted) {
				Transform t = playerObjects [i].transform;
				total = total + t.position;
			}
		}

		return total / playerObjects.Length;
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
		int numPlayers = 0;
		foreach (Player p in State.players.Values) {
			if (p.lives > 0) {
				numPlayers++;
			}
		}

		return numPlayers;
	}

	public void EndGame() {
		if (gameOver) {
			el.Back ();
		} else {
			gameOver = true;
			timeText.enabled = true;
			winnerText.enabled = true;
			timeRemaining = 10f;

			List<Player> winners = GetWinners ();
			string winnerStr = "";
			foreach(Player p in winners) {
				winnerStr = winnerStr + ", " + p.name;
			}

			if (winners.Count > 0) {
				winnerText.text = winnerStr.Substring(2) + " wins!";
			} else {
				winnerText.text = "Everyone lost!";
			}

			if(State.lastLoser == null) {
				State.lastLoser = GetLoser ();
			}

			State.lastWinner = winners [0];
		}
	}

	public List<Player> GetWinners() {
		List<Player> winners = new List<Player>();
		float highScore = float.NegativeInfinity;

		foreach (Player p in State.players.Values) {
			highScore = Math.Max (highScore, p.score);
		}

		foreach (Player p in State.players.Values) {
			if (p.lives > 0) {
				if (p.score >= highScore) {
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
				if (p.score < loser.score) {
					loser = p;
				}
			}
		}

		return loser;
	}
}

