using UnityEngine;
using System.Collections.Generic;

public class Bomb : MonoBehaviour
{
	private float radius = 20f;
	private float power = 25000f;
	private AudioSource audioSource;

	void Start () {
		audioSource = GetComponent<AudioSource>();
		audioSource.volume = Options.SfxVolume;
		ParticleSystem[] systems = GetComponentsInChildren<ParticleSystem>();

		foreach (ParticleSystem system in systems)
		{
			system.Clear();
			system.Stop ();
			system.GetComponent<ParticleSystemRenderer> ().enabled = false;
		}
	}

	public void Explode() {
		audioSource.volume = Options.SfxVolume;
		Color c = GetComponent<Renderer> ().material.color;
		c.a = 0f;
		GetComponent<Renderer> ().material.color = c;


		Vector3 explosionPos = GetComponent<Rigidbody>().position;
		Collider[] colliders = Physics.OverlapSphere(explosionPos, radius);
		foreach (Collider hit in colliders) {
			Rigidbody rb = hit.GetComponent<Rigidbody>();

			if (rb != null && rb != GetComponent<Rigidbody>()) {
				rb.AddExplosionForce (power, explosionPos, radius, 3.0F, ForceMode.Acceleration);
			}

		}

		float multiplier = 1f;
		float duration = 0;
		var systems = GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem system in systems)
		{
			system.GetComponent<ParticleSystemRenderer> ().enabled = true;
			system.startSize *= multiplier;
			system.startSpeed *= multiplier;
			system.startLifetime *= Mathf.Lerp(multiplier, 1, 0.5f);
			system.Clear();
			system.Play();
			duration = Mathf.Max (duration, system.duration);
		}

		Debug.Log (audioSource.clip);
		audioSource.PlayOneShot (audioSource.clip);
		GetComponent<Renderer> ().enabled = false;
		Destroy (this.gameObject, Mathf.Max(audioSource.clip.length, duration));
	}
}

