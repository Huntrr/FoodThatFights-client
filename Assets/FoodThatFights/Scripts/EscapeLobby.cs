using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using SocketIO;
using System.Collections.Generic;

public class EscapeLobby : MonoBehaviour {

	public string escapeScene = "ConnectScreen";
	public string escapeView = "join-room";
	public SocketIOComponent socket;

	// Update is called once per frame
	void Update () {
		if (Input.GetKeyUp (KeyCode.Escape)) {
			Back ();
		}
	}

	public void Back() {
		SceneManager.LoadScene (escapeScene);
		Dictionary<string, string> data = new Dictionary<string, string>();
		data ["type"] = "GOTO";
		data ["screen"] = escapeView;
		socket.Emit ("BROADCAST", new JSONObject (data));
	}
}
