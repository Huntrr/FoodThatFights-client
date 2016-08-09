using UnityEngine;

public class ExitOnEscape : MonoBehaviour {
	// Update is called once per frame
	void Update () {
		if (Input.GetKeyUp (KeyCode.Escape)) {
			Exit ();
		}
	}

	public void Exit() {
		#if UNITY_EDITOR
		// set the PlayMode to stop
		#else
		Application.Quit();
		#endif 
	}
}
