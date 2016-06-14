using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
	public LevelLoader levelLoader;
	public CharacterLoader charLoader;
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

	void Start () {
		mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();


		// spawn level
		stage = (GameObject)Instantiate (levelLoader.Load(State.level.slug));

		if (spawns == null) {
			spawns = GameObject.FindGameObjectsWithTag ("Respawn");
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
		if (Input.GetKeyDown(KeyCode.Space))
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

		if (State.time > 0) {
			timeRemaining -= Time.deltaTime;
		} else {
			timeText.enabled = false;
		}

		Vector3 v = AveragePosition ();
		ghost.transform.position = v;

		for (int i = 0; i < playerObjects.Length; i++) {
			ghosts [i].transform.position = playerObjects [i].transform.position;
		}

		UpdateGUI ();
	}

	Vector3 AveragePosition() {
		Vector3 total = new Vector3 (0f, 0f, 0f);

		for (int i = 0; i < playerObjects.Length; i++) {
			Transform t = playerObjects [i].transform;
			total = total + t.position;
		}

		return total / playerObjects.Length;
	}

	void UpdateGUI() {
		if (State.time > 0) {
			int minutes = (int)(timeRemaining / 60);
			int seconds = (int)(timeRemaining - 60 * minutes);

			string s_minutes = minutes.ToString ();
			string s_seconds = seconds.ToString ();
			while (s_seconds.Length < 2) {
				s_seconds = "0" + s_seconds;
			}
			timeText.text = s_minutes + ":" + s_seconds;
		}
	}
}

