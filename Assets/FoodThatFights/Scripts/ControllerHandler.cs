using UnityEngine;
using System.Collections;
using SocketIO;
using System.Collections.Generic;

public class ControllerHandler : MonoBehaviour {
	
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
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
