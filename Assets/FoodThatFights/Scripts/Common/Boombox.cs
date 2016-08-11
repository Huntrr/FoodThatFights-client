using UnityEngine;
using System.Collections;

public class Boombox : MonoBehaviour {
	protected static Boombox instance;

	public string identifier = "default";
	private bool oncePer = false;
	AudioSource audioSource;
	public AudioClip[] music;

	void Start() {
		if (audioSource == null) {
			audioSource = GetComponent<AudioSource> ();
		}
	}

	void Update() {
		if (!audioSource.isPlaying && instance == this) {
			audioSource.clip = GetAudio ();
			audioSource.Play ();
		}

		audioSource.volume = Options.MusicVolume;
	}

	public AudioClip GetAudio() {
		int ind = Random.Range (0, music.Length);
		Debug.Log ("index for next clip: " + ind);
		return music[ind];
	}

	public static Boombox GetInstance() {
		return instance;
	}

	public string GetName() {
		return identifier;
	}

	void SetNewInstance() {
		if (!oncePer) {
			oncePer = true;
			if (instance != null) {
				Destroy (instance.gameObject);
			}
			instance = this;
			audioSource.clip = GetAudio ();
			audioSource.Play ();
			instance.transform.parent = null;
			DontDestroyOnLoad (this);
			audioSource.volume = Options.MusicVolume;
		}
	}

	void Awake() {
		if (audioSource == null) {
			audioSource = GetComponent<AudioSource> ();
		}

		if (instance != null && instance.GetName ().Equals (identifier)) {
			// if the same music player already exists
			Destroy (this.gameObject);
			return;
		} else {
			if (instance != null) {
				StartCoroutine(instance.FadeOut(x => {
					SetNewInstance();
				}));
			} else {
				SetNewInstance ();
			}
		}

	}


	protected IEnumerator FadeIn(System.Action<int> cb)
	{
		audioSource.volume = 0.0f;
		audioSource.Play ();

		float t = 0.0f;
		while (t < Options.MusicVolume) {
			t += Time.deltaTime;
			audioSource.volume = t;
			yield return new WaitForSeconds(0.05f);
		}

		cb (1);
	}

	protected IEnumerator FadeOut(System.Action<int> cb)
	{
		float t = Options.MusicVolume;
		while (t > 0.0f) {
			t -= Time.deltaTime * 2;
			audioSource.volume = t;
			yield return new WaitForSeconds(0f);
		}
		audioSource.volume = 0.0f;
		yield return new WaitForSeconds(1f);
		audioSource.Stop ();

		cb (1);
	}
}