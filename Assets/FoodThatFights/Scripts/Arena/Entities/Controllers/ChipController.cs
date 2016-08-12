using UnityEngine;

public class ChipController : PlayerController {
	Grabber left;
	Rigidbody rbLeft;

	Grabber right;
	Rigidbody rbRight;

	Rigidbody rbUp;
	Rigidbody rbDown;

	bool isSpecial = false;

	[Header("Movement")]
	[Tooltip("A multiplier on the amount of force applied to the icecream sandwich grabbers on movement")]
	public float FORCE_MULTIPLIER;


	protected override void Start() {
		base.Start ();

		left = transform.Find ("Left").GetComponent<Grabber> ();
		rbLeft = left.GetComponent<Rigidbody> ();

		right = transform.Find ("Right").GetComponent<Grabber> ();
		rbRight = right.GetComponent<Rigidbody> ();

		rbUp = transform.Find ("Up").GetComponent<Rigidbody> ();
		rbDown = transform.Find ("Down").GetComponent<Rigidbody> ();
	}

	protected override void FixedUpdate() {
		base.FixedUpdate();

		if(!dead && Time.timeScale > 0) {
			/* MOVEMENT CONTROLS */
			if (camera != null && player.stamina > 0) {
				Vector3 outAxis = Vector3.ProjectOnPlane (camera.transform.forward * -1, Vector3.up).normalized;
				Vector3 acrossAxis = Vector3.ProjectOnPlane (camera.transform.right, Vector3.up).normalized;

				HandleMotion (pi.GetRotation (PhoneAxis.Y), outAxis);
				HandleMotion (pi.GetRotation (PhoneAxis.X), acrossAxis);
			}


			/* GRIP MANAGEMENT */
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.LEFT)) {
					left.Grip ();
				}

				if (pi.GetTouch (TouchPosition.RIGHT)) {
					right.Grip ();
				}
			}
		}
	}

	protected override void Update() {
		base.Update ();
		if (!dead && Time.timeScale > 0) {
			if(player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.LEFT) || pi.GetTouch (TouchPosition.RIGHT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
				}
			}

			isSpecial = false;
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					player.AddStamina (SPECIAL_RATE * Time.deltaTime);
					isSpecial = true;
				}
			}
		}
	}

	protected override void LateUpdate() {
		base.LateUpdate();

		UIObj.transform.position = transform.position + Vector3.up * 15f;
	}

	void HandleMotion(float magnitude, Vector3 axis) {
		float multiplier = FORCE_MULTIPLIER;
		ForceCorner (rbLeft, axis, magnitude, multiplier);
		ForceCorner (rbRight, axis, magnitude, multiplier);
		ForceCorner (rbUp, axis, magnitude, multiplier);
		ForceCorner (rbDown, axis, magnitude, multiplier);
		/* for ice cream sandwich, ForceCorner around the camera `axis` instead of around `rotateAxis` */
	}

	protected override bool IsGrabbing(Rigidbody r) {
		return left.IsGrabbing(r) || right.IsGrabbing(r);
	}

}