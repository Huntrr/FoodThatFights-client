using UnityEngine;
using System.Collections;

public class HUDDisplayToggle : MonoBehaviour {
	
	// Update is called once per frame
	void Update () {
		if(Input.GetKeyDown(KeyCode.H)) {
			State.displayHUD = !State.displayHUD;
		}
	}
}
