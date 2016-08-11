using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ConnectMenu : MonoBehaviour {

	public Canvas main;
	public Canvas credits;
	public Canvas options;

	public void Start() {
		GotoMain ();
	}

	public void Exit() {
		#if UNITY_EDITOR
		// set the PlayMode to stop
		#else
		Application.Quit();
		#endif 
	}

	public void GotoCredits() {
		main.gameObject.SetActive (false);
		options.gameObject.SetActive(false);
		credits.gameObject.SetActive (true);
	}

	public void GotoMain() {
		main.gameObject.SetActive (true);
		options.gameObject.SetActive(false);
		credits.gameObject.SetActive (false);
	}

	public void GotoOptions() {
		main.gameObject.SetActive (false);
		options.gameObject.SetActive(true);
		credits.gameObject.SetActive (false);
	}
}
