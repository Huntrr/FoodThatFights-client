using UnityEngine;
using System.Collections;

public class MangoController : PlayerController {
	Grabber grabber;
	Rigidbody rbGrabber;

	Grabber secondGrabber;
	Rigidbody rbSecondGrabber;

	bool isSpecial = false;

	protected override void Start() {
		base.Start ();
		grabber = transform.Find ("Left").GetComponent<Grabber> ();
		rbGrabber = grabber.GetComponent<Rigidbody> ();

		secondGrabber = transform.Find ("Right").GetComponent<Grabber> ();
		rbSecondGrabber = secondGrabber.GetComponent<Rigidbody> ();

		JUMP_STRENGTH = 70000;
		SPECIAL_RATE = -15;
		GRIP_RATE = -18;
	}

	protected override void Update() {
		base.Update ();

		if (!dead) {
			if (Camera.current != null) {
				Vector3 forward = Vector3.ProjectOnPlane (Camera.current.transform.right, Vector3.up).normalized;
				Vector3 left = Vector3.ProjectOnPlane (Camera.current.transform.forward, Vector3.up).normalized;

				Debug.DrawRay (rb.position, forward * 100, Color.red, 0.01f, true);
				Debug.DrawRay (rb.position, left * 100, Color.red, 0.01f, true);
				if (player.stamina > 0) {
					if (!isSpecial) {
						rb.AddTorque (left * pi.GetRotation (PhoneAxis.Y) * 90f * Time.deltaTime, ForceMode.Acceleration);
						rb.AddTorque (forward * pi.GetRotation (PhoneAxis.X) * -90f * Time.deltaTime, ForceMode.Acceleration);
					} else {
						rb.AddForce (forward * pi.GetRotation (PhoneAxis.Y) * -75f * Time.deltaTime, ForceMode.Acceleration);
						rb.AddForce (left * pi.GetRotation (PhoneAxis.X) * -75f * Time.deltaTime, ForceMode.Acceleration);
					}
				}

			}

			if (player.stamina >= 3) {
				if (pi.GetTouch (TouchPosition.LEFT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
					grabber.Grip (true, 15);
				}

				if (pi.GetTouch (TouchPosition.RIGHT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
					secondGrabber.Grip (true, 15);
				}
			}


			isSpecial = false;
			if (player.stamina > 10) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					player.AddStamina (SPECIAL_RATE * Time.deltaTime);

					rb.AddForce (Vector3.up * 100000 * Time.deltaTime);

					if (Vector3.Angle (transform.up, Vector3.up) < 5) {
						rb.AddTorque (transform.up * 10000000 * Time.deltaTime);
					} else {
						rb.AddTorque (Vector3.Cross (transform.up, Vector3.up) * 10000000 * Time.deltaTime);
					}

					isSpecial = true;
				}
			}
		}
	}
}