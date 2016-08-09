using System;
using UnityEngine;

public class VelocityFixer : MonoBehaviour
{
	Vector3 velocity = Vector3.zero;
	Vector3 angular = Vector3.zero;
	float time = 0.5f;

	Rigidbody rb;

	public void Start() {
		rb = GetComponent<Rigidbody> ();
		velocity = rb.velocity;
		angular = rb.angularVelocity;
	}
	
	public void Update() {
		time -= Time.deltaTime;

		if (time <= 0) {
			Destroy (this);
		}
	}

	public void FixedUpdate() {
		rb.velocity = velocity;
		rb.angularVelocity = angular;
	}
}

