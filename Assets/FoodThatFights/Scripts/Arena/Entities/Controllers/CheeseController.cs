using UnityEngine;
using System.Collections;

public class CheeseController : PlayerController {
	Grabber TLg;
	Rigidbody TLrb;

	Grabber TRg;
	Rigidbody TRrb;

	Grabber BLg;
	Rigidbody BLrb;

	Grabber BRg;
	Rigidbody BRrb;

	bool isSpecial = false;

	protected override void Start() {
		base.Start ();
		TLg = transform.Find ("TL").GetComponent<Grabber> ();
		TLrb = TLg.GetComponent<Rigidbody> ();

		TRg = transform.Find ("TR").GetComponent<Grabber> ();
		TRrb = TRg.GetComponent<Rigidbody> ();

		BLg = transform.Find ("BL").GetComponent<Grabber> ();
		BLrb = BLg.GetComponent<Rigidbody> ();

		BRg = transform.Find ("BR").GetComponent<Grabber> ();
		BRrb = BRg.GetComponent<Rigidbody> ();

		JUMP_STRENGTH = 50000;
	}

	protected override void Update() {
		base.Update ();

		UIObj.transform.position = transform.position + Vector3.up * 4f;

		if (!dead) {
			if (Camera.current != null) {

				Vector3 outAxis = Vector3.ProjectOnPlane (Camera.current.transform.forward * -1, Vector3.up).normalized;
				Vector3 acrossAxis = Vector3.ProjectOnPlane (Camera.current.transform.right, Vector3.up).normalized;

				if (player.stamina > 0) {
					HandleMotion (pi.GetRotation (PhoneAxis.Y), outAxis);
					HandleMotion (pi.GetRotation (PhoneAxis.X), acrossAxis);
				}

			}

			if (player.stamina >= 3) {
				if (pi.GetTouch (TouchPosition.TOP_LEFT)) {
					TLg.Grip ();
				}

				if (pi.GetTouch (TouchPosition.TOP_RIGHT)) {
					TRg.Grip ();
				}

				if (pi.GetTouch (TouchPosition.BOTTOM_LEFT)) {
					BLg.Grip ();
				}

				if (pi.GetTouch (TouchPosition.BOTTOM_RIGHT)) {
					BRg.Grip ();
				}

				if (pi.GetTouch (TouchPosition.LEFT) || pi.GetTouch (TouchPosition.RIGHT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
				}
			}


			isSpecial = false;
			if (player.stamina > 10) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					// SWING!
				}
			}
		}
	}
		

	void HandleMotion(float magnitude, Vector3 axis) {
		Vector3 rotateAxis = ClosestAxis (axis);

		Debug.DrawRay (transform.position, rotateAxis * 20, Color.red, 0.1f);

		//rb.AddTorque (rotateAxis * magnitude * -100 * Time.deltaTime, ForceMode.Acceleration);

		float multiplier = 100f;
		ForceCorner (TRrb, axis, magnitude, multiplier);
		ForceCorner (TLrb, axis, magnitude, multiplier);
		ForceCorner (BRrb, axis, magnitude, multiplier);
		ForceCorner (BLrb, axis, magnitude, multiplier);
	}


}