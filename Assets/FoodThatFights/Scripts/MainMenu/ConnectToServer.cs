using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using SocketIO;

public class ConnectToServer : MonoBehaviour {

	public InputField serverField;
	//public string defaultServer = "localhost:3000";
	public string port = "3000";
	public Text errorField;
	public SocketIOComponent socket;

	// Use this for initialization
	void Start () {
		serverField.text = Network.player.ipAddress + ":3000";

		State.Reset ();
	}
	
	// Update is called once per frame
	void Update () {
		if (serverField.isActiveAndEnabled && Input.GetKey (KeyCode.Return)) {
			Submit ();
		}
	}

	// Called when button or enter is pressed
	public void Submit () {
		State.url = serverField.text;

		socket.url = "ws://" + State.url + "/socket.io/?EIO=4&transport=websocket";
		socket.WakeUp ();
		socket.autoConnect = true;
		socket.Connect ();

		errorField.text = "Connecting... If this takes more than a few seconds, the server is probably down.";

		socket.On ("hello?", (SocketIOEvent e) => {
			errorField.text = "Connected! Getting GAME CODE.";
			socket.Emit("hello, i am a server!");
		});

		socket.On ("SET GAMECODE", (SocketIOEvent e) => {
			errorField.text = "All set!";
			State.gameCode = e.data.GetField("code").ToString().Trim('"');
			SceneManager.LoadScene ("LobbyScene");
		});
	}
}
