using UnityEngine;
using System.Collections;

public class KetchupCollect : MonoBehaviour {
	[Tooltip("How long this ketchup will live for.")]
	public float timeToLive;

	[Tooltip("Noise played upon collection.")]
	public AudioClip collectNoise;

	private AudioSource audioSource;

	bool done = false;

	void Start() {
		audioSource = GetComponent<AudioSource>();
		audioSource.volume = Options.SfxVolume;
	}
	// Update is called once per frame
	void Update () {
		timeToLive -= Time.deltaTime;

		if(timeToLive <= 0) {
			Destroy(this.gameObject);
		}
	}

	void OnTriggerEnter(Collider c) {
		if(!done) {
			PlayerController pc = c.gameObject.GetComponentInParent<PlayerController>();

			if(pc != null) {
				done = true;
				// collision was with a player
				pc.GetPlayer().AddScore(1);
				audioSource.PlayOneShot(collectNoise);
				Destroy(this.gameObject, collectNoise.length);
			}
		}
	}
}
