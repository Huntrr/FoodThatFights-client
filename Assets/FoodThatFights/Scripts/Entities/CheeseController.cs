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

		JUMP_STRENGTH = 1500000;
	}

	protected override void Update() {
		base.Update ();

		if (!dead) {
			if (Camera.current != null) {

				if (player.stamina > 0) {
					// movement stuff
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
}