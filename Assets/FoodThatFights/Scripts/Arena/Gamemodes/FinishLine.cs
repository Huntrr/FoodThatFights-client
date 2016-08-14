using UnityEngine;

public class FinishLine : MonoBehaviour {
	[Tooltip("Noise played upon collection.")]
	public AudioClip collectNoise;

	private AudioSource audioSource;

	bool done = false;

	void Start() {
		audioSource = GetComponent<AudioSource>();
		audioSource.volume = Options.SfxVolume;
	}

	void OnTriggerEnter(Collider c) {
		if(!done) {
			PlayerController pc = c.gameObject.GetComponentInParent<PlayerController>();

			if(pc != null) {
				done = true;
				// collision was with a player
				pc.GetPlayer().AddScore(100);
				audioSource.PlayOneShot(collectNoise);
				GameObject.Find("Scripts").GetComponent<LevelManager>().EndGame();
			}
		}
	}
}
