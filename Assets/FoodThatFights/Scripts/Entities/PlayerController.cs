using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour {
	public Canvas UI;

	private Player player;
	private PInput pi;

	private GameObject[] respawns;

	private Rigidbody rb;

	float distToGround;

	public void SetPlayer(Player p) {
		player = p;
		pi = p.input;
	}

	void Start() {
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

		return localPoint;
	}
		
	void Update() {
		rb.AddTorque (transform.up * pi.GetRotation (PhoneAxis.Y) * 100);
		rb.AddTorque (transform.forward * pi.GetRotation (PhoneAxis.X) * 100);

		if (pi.GetMagnitude () > 6 && IsGrounded()) {
			rb.AddForce (new Vector3 (0, 1000, 0));
		}


	}

	bool IsGrounded() {
		return Physics.Raycast (transform.position, Vector3.up, distToGround + 0.1f);
	}
}