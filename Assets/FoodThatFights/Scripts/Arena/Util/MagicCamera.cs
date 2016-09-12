using UnityEngine;
using System.Collections.Generic;

public class MagicCamera : MonoBehaviour {
	Camera cam;
	float PAN_SPEED = 20f; // speed at which camera pans. 1 is slow. this is multiplier
	float PAN_THRESHHOLD = 0f; // if magnitude of movement is below this threshold, camera won't pan (to stop motion sickness?)

	float ZOOM_SPEED = .8f;
	float ZOOM_THRESHOLD = 1.05f;
	float ZOOM_MAX_SPEED = 7.0f;
	float ZOOM_PADDING = 150f; // # of pixels to add to width on each side of screen
	float ZOOM_MIN = 30f; // min fov
	float ZOOM_MAX = 90f; // max fov

	// Use this for initialization
	void Start () {
		cam = GetComponent<Camera> ();

		// antialias and bloom?
		UnityStandardAssets.ImageEffects.BloomOptimized bloom = GetComponent<UnityStandardAssets.ImageEffects.BloomOptimized>();
		if(bloom != null) {
			bloom.enabled = Options.Bloom;
		} 

		UnityStandardAssets.ImageEffects.Antialiasing antialias = GetComponent<UnityStandardAssets.ImageEffects.Antialiasing>();
		if(antialias != null) {
			antialias.enabled = Options.Antialiasing;
		} 

		UnityStandardAssets.ImageEffects.MotionBlur blur = GetComponent<UnityStandardAssets.ImageEffects.MotionBlur>();
		if(blur != null) {
			blur.enabled = Options.Blur;
		} 
	}

	bool IsInFrontOfThis(GameObject go) {
		Vector3 lookAtVector = go.transform.position - transform.position;

		return Vector3.Dot(lookAtVector, transform.forward) > 0;
	}
	
	// Update is called once per frame
	void LateUpdate () {
		GameObject[] gos = GameObject.FindGameObjectsWithTag ("Player");
		List<GameObject> livingPlayers = new List<GameObject>();

		foreach(GameObject go in gos)
		{
			PlayerController pc = go.GetComponent<PlayerController> ();
			if (pc != null && !pc.IsDead() && IsInFrontOfThis(go))
				livingPlayers.Add (go);
		}

		if (livingPlayers.Count != gos.Length) {
			gos = livingPlayers.ToArray ();
		}

		if (gos.Length > 0) {
			/* FIRST DO PAN */
			Rect bounds = GetExtremes (WorldToScreenCoords(GetPositions(gos)));
			Ray sptr = cam.ScreenPointToRay (bounds.center);

			Vector3 direction = Vector3.ProjectOnPlane(sptr.direction, transform.forward);
			float magnitude = direction.magnitude;
			Vector3 motion = direction.normalized * (magnitude * magnitude) * PAN_SPEED;
			if(motion.magnitude > PAN_THRESHHOLD) {
				//Debug.Log(motion.magnitude);
				transform.position = transform.position + motion;
			}

			/* THEN DO ZOOM ZOOM */
			float width = bounds.width + ZOOM_PADDING * 2;
			float height = bounds.height + ZOOM_PADDING * 2;
			float amnt = Mathf.Max (width / cam.pixelWidth, height / cam.pixelHeight);
			float zoom = 0;

			if (amnt > 1) {
				// zoom out
				zoom = 1 * amnt * amnt * ZOOM_SPEED;
			} else {
				// zoom in
				amnt = 1 / amnt;
				zoom = -1 * amnt * amnt * ZOOM_SPEED;
			}

			if (amnt > ZOOM_THRESHOLD) {
				float newFov = cam.fieldOfView + Mathf.Min(zoom, ZOOM_MAX_SPEED);
				cam.fieldOfView = Mathf.Max(ZOOM_MIN, Mathf.Min(ZOOM_MAX, newFov));
			}
		}
	}

	Vector3[] GetPositions(GameObject[] objects) {
		Vector3[] result = new Vector3[objects.Length];
		for (int i = 0; i < objects.Length; i++) {
			result [i] = objects [i].transform.position;
		}

		return result;
	}

	Vector3[] WorldToScreenCoords(Vector3[] coords) {
		Vector3[] result = new Vector3[coords.Length];
		for (int i = 0; i < coords.Length; i++) {
			result [i] = cam.WorldToScreenPoint (coords [i]);
		}

		return result;
	}

	Rect GetExtremes(Vector3[] screenCoords) {
		float minX = screenCoords [0].x;
		float minY = screenCoords [0].y;
		float maxX = screenCoords [0].x;
		float maxY = screenCoords [0].y;

		for (int i = 1; i < screenCoords.Length; i++) {
			if (screenCoords [i].x < minX) {
				minX = screenCoords [i].x;
			} else if (screenCoords [i].x > maxX) {
				maxX = screenCoords [i].x;
			}

			if (screenCoords [i].y < minY) {
				minY = screenCoords [i].y;
			} else if (screenCoords [i].y > maxY) {
				maxY = screenCoords [i].y;
			}
		}

		return new Rect (minX, minY, maxX - minX, maxY - minY);
	}
}
