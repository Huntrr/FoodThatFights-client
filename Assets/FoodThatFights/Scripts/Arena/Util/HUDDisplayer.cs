using UnityEngine;

public class HUDDisplayer : MonoBehaviour {
	bool displayed;
	CanvasGroup cg;

	void Start() {
		cg = GetComponent<CanvasGroup>();

		displayed = State.displayHUD;
		cg.alpha = displayed ? 1f : 0f;
	}

	// Update is called once per frame
	void Update () {
		if(State.displayHUD != displayed) {
			displayed = State.displayHUD;
			cg.alpha = displayed ? 1f : 0f;
		}
	}
}
