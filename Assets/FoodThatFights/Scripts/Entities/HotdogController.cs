using UnityEngine;
using System.Collections;

public class HotdogController : PlayerController {
	Grabber left;
	Rigidbody rbLeft;

	Grabber right;
	Rigidbody rbRight;

	protected override void Start() {
		base.Start ();
		left = transform.Find ("Left").GetComponent<Grabber> ();
		rbLeft = left.GetComponent<Rigidbody> ();

		right = transform.Find ("Right").GetComponent<Grabber> ();
		rbRight = right.GetComponent<Rigidbody> ();
	}

	protected override void Update() {
		base.Update ();

		Vector3 rotateAxis = -1 * Vector3.Cross (transform.forward, Vector3.up).normalized;
		Vector3 forceAxis = 1 * Vector3.Cross (transform.forward, rotateAxis).normalized;

		/*
		Debug.DrawRay (rbLeft.position, forceAxis * -100, Color.red, 0.1f, true);
		Debug.DrawRay (rbRight.position, forceAxis * 100, Color.red, 0.1f, true);
		Debug.DrawRay (rb.position, rotateAxis * -100, Color.red, 0.1f, true);
		*/

		if (player.stamina >= 10) {

			Debug.DrawRay (rbRight.position, forceAxis *  pi.GetRotation (PhoneAxis.Y) * 10, Color.red, 0.1f, true);
			Debug.DrawRay (rbLeft.position, forceAxis * pi.GetRotation (PhoneAxis.Y) * -10, Color.red, 0.1f, true);
			Debug.DrawRay (rb.position, rotateAxis * pi.GetRotation (PhoneAxis.Y) * 10, Color.red, 0.1f, true);

			rbRight.AddForce (forceAxis * pi.GetRotation (PhoneAxis.Y) * 100000000, ForceMode.Acceleration);
			rbLeft.AddForce (forceAxis * pi.GetRotation (PhoneAxis.Y) * -100000000, ForceMode.Acceleration);
			rb.AddTorque (rotateAxis * pi.GetRotation (PhoneAxis.Y) * -100000);

			//rb.AddForce (Vector3.up * pi.GetRotation (PhoneAxis.Y) * 15);
			rb.AddTorque (transform.forward * pi.GetRotation (PhoneAxis.X) * 80000, ForceMode.Acceleration);
		}


		if (player.stamina >= 10) {
			if (pi.GetTouch (TouchPosition.LEFT)) {
				left.Grip ();
			}

			if (pi.GetTouch (TouchPosition.RIGHT)) {
				right.Grip ();
			}

			if (pi.GetTouch (TouchPosition.LEFT) || pi.GetTouch (TouchPosition.RIGHT)) {
				player.stamina -= 10 * Time.deltaTime;
			}
		}
	}
}