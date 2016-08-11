using UnityEngine;
using System.Collections;

public class ThumpHandler : MonoBehaviour {
	public AudioClip[] thumps;

	private AudioSource thumper;
	private float cooldown = 0;
	private float COOLDOWN_LENGTH = 0.25f;
	private float MAX_VELOCITY = 60f;
	private float MIN_VELOCITY = 5f;

	// Use this for initialization
	void Start () {
		thumper = GetComponent<AudioSource> ();
		thumper.volume = Options.SfxVolume;
	}

	AudioClip GetClip() {
		return thumps [Random.Range (0, thumps.Length)];
	}
	
	// Update is called once per frame
	void Update () {
		if (cooldown > 0) {
			cooldown -= Time.deltaTime;
		}
	}

	public void TriggerCollision(Rigidbody thisRb, Collision c) {
		
		if (cooldown <= 0 && c.relativeVelocity.magnitude >= MIN_VELOCITY) {
			cooldown = COOLDOWN_LENGTH;

			// only play the noise if this is the faster collider
			if (c.rigidbody == null || thisRb.velocity.magnitude > c.rigidbody.velocity.magnitude) {
				thumper.volume = Options.SfxVolume;
				float intensity = Mathf.Clamp (c.relativeVelocity.magnitude / MAX_VELOCITY, 0, 1);
				thumper.PlayOneShot (GetClip (), intensity);
			}

			// only do damange if this is the slower collider
			if (c.rigidbody != null && thisRb.velocity.magnitude < c.rigidbody.velocity.magnitude) {
				PlayerController pc = GetComponent<PlayerController> ();
				if (pc != null) {
					pc.TriggerCollision (thisRb, c);
				}
			}
		}
	}
}
