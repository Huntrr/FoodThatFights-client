using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour {
	public Canvas UI;


	private Canvas UIObj = null;
	private Text UIName;
	private Text UILives;
	private Slider UIStamina;
	private SliderColorc UIFill;

	protected Camera camera;

	protected Player player;
	protected PInput pi;

	private GameObject[] respawns;

	protected Rigidbody rb;

	float distToGround;

	public void SetCamera(Camera c) {
		camera = c;
	}

	public void SetPlayer(Player p) {
		player = p;
		pi = p.input;

		if (UIObj == null) {
			UIObj = (Canvas)Instantiate (UI);
			UIName = UIObj.transform.Find ("Name").GetComponent<Text> ();
			UIStamina = UIObj.transform.Find ("Slider").GetComponent<Slider> ();
			UILives = UIObj.transform.Find ("Lives").GetComponent<Text> ();
			UIFill = UIObj.GetComponent<SliderColorc> (); 

			UIFill.SetAlpha (0.25f);
		}

		UIName.text = p.name;
	}

	protected virtual void Start() {
		Debug.Log ("SPAWN PLAYER");
		distToGround = GetComponent<Collider> ().bounds.extents.y;
	
		rb = GetComponent<Rigidbody> ();

		respawns = GameObject.FindGameObjectsWithTag ("Respawn");
		for (int i = 0; i < respawns.Length; i++) {
			Color c = respawns [i].GetComponent<Renderer> ().material.color;
			c.a = 0;
			respawns [i].GetComponent<Renderer> ().material.color = c;
		}

		rb.isKinematic = true;
		transform.position = GetSpawn();
		rb.isKinematic = false;
	}

	Vector3 GetSpawn() {
		GameObject spawn = respawns [State.rnd.Next (0, respawns.Length)];
		Vector3 localPoint = new Vector3 ();

		Renderer rend = spawn.GetComponent<Renderer> ();
		localPoint.x = rend.bounds.min.x + (rend.bounds.max.x - rend.bounds.min.x) * (float) State.rnd.NextDouble();
		localPoint.y = rend.bounds.min.y + (rend.bounds.max.y - rend.bounds.min.y) * (float) State.rnd.NextDouble();
		localPoint.z = spawn.transform.position.z;

		Debug.Log ("SPAWN AT " + localPoint.ToString ());
		return localPoint;
	}
		
	protected virtual void Update() {
		UILives.text = "\u2665" + player.lives;
		UIStamina.value = (float) player.stamina / (float) player.maxStamina;
		UIObj.transform.position = transform.position + Vector3.up * distToGround * 4;
		if (camera != null) {
			Vector3 v = camera.transform.position - transform.position;
			v.x = v.z = 0.0f;
			UIObj.transform.LookAt (camera.transform.position - v); 
			UIObj.transform.Rotate (0, 180, 0);
		}

		if (player.stamina >= 15) {
			if (pi.GetMagnitude () > 6 && IsGrounded ()) {
				rb.AddForce (new Vector3 (0, 12500, 0), ForceMode.Acceleration);
				player.stamina -= 15;
			}
		}

		player.stamina += 5 * Time.deltaTime;

		if (player.stamina <= 10) {
			UIFill.Color (Color.red);
		} else {
			UIFill.Color (Color.cyan);
		}
	}

	bool IsGrounded() {
		return Physics.Raycast (transform.position, -1 * Vector3.up, distToGround + 0.1f);
	}
}