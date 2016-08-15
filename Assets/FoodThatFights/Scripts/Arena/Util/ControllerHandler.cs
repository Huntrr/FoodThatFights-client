using UnityEngine;
using SocketIO;
using System.Collections.Generic;

public class ControllerHandler : MonoBehaviour {
	// TODO: handle webrtc here
	public SocketIOComponent socket;

	// Use this for initialization
	void Start () {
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

		socket.On ("CONTROLLER", OnSocketController);
		socket.On("DEL PLAYER", socketDeletePlayer);
	}

	void socketDeletePlayer(SocketIOEvent e) {
		Debug.Log("got DEL PLAYER: " + e.data);
		string id = e.data.GetField("id").ToString().Trim('"');
		State.players.Remove (id);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnSocketController(SocketIOEvent e) {
		string id = e.data.GetField ("id").str;
		JSONObject diff = e.data.GetField ("diff");
		//Debug.Log ("controller update from " + id);

		Player p = null;
		State.players.TryGetValue (id, out p);

		if (p != null) {
			p.input.UpdateControls (diff);
		}
	}
}
