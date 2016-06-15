using UnityEngine;
using System.Collections.Generic;

public class Bomb : MonoBehaviour
{
	public float radius = 10f;
	public float power = 50f;

	public void Explode() {
		Vector3 explosionPos = transform.position;
		Collider[] colliders = Physics.OverlapSphere(explosionPos, radius);
		foreach (Collider hit in colliders) {
			Rigidbody rb = hit.GetComponent<Rigidbody>();

			if (rb != null) {
				rb.AddExplosionForce (power, explosionPos, radius, 3.0F);
			}

		}

		var exp = GetComponent<ParticleSystem>();
		if (exp != null) {
			exp.Play ();
			Destroy (this.gameObject, exp.duration);
		} else {
			Destroy (this.gameObject);
		}
	}
}

