using UnityEngine;
using System.Collections;

public class MangoController : PlayerController {
	Grabber grabber;
	Rigidbody rbGrabber;

	bool isSpecial = false;

	protected override void Start() {
		base.Start ();
		grabber = transform.Find ("Left").GetComponent<Grabber> ();
		rbGrabber = grabber.GetComponent<Rigidbody> ();

		JUMP_STRENGTH = 1;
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
					rb.AddTorque (left * pi.GetRotation (PhoneAxis.Y) * 0.1f, ForceMode.Acceleration);
					rb.AddTorque (forward * pi.GetRotation (PhoneAxis.X) * -0.1f, ForceMode.Acceleration);
				}

			}

			if (player.stamina >= 3) {
				if (pi.GetTouch (TouchPosition.LEFT) || pi.GetTouch (TouchPosition.RIGHT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
					grabber.Grip ();
				}
			}


			if (player.stamina > 10) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					rb.AddForce (Vector3.up * 700);
					player.AddStamina (SPECIAL_RATE * Time.deltaTime);
					rb.AddTorque (transform.right * 1000);

					if (!isSpecial) {
						rb.MoveRotation (Quaternion.LookRotation (Vector3.left));
					}
					isSpecial = true;
				} else {
					isSpecial = false;
				}
			} else {
				isSpecial = false;
			}
		}
	}
}