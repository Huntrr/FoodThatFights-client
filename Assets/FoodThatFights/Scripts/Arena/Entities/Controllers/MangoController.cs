using UnityEngine;
using System.Collections;

public class MangoController : PlayerController {
	Grabber grabber;
	Rigidbody rbGrabber;

	Grabber secondGrabber;
	Rigidbody rbSecondGrabber;
	AudioSource audioSource;

	bool isSpecial = false;
	bool stoppedHeliNoise = true;

	[Header("Movement")]
	[Tooltip("A multiplier on the torque applied to the mango during regular rolling movement")]
	public float SPEED;
	
	[Header("Mangocopter")]
	[Tooltip("Magnitude of the force to be applied in moving the mangocopter laterally")]
	public float SPECIAL_SPEED;

	[Tooltip("Magnitude of the force to be applied in moving the mangocopter up vertically")]
	public float SPECIAL_LIFT;

	[Tooltip("Magnitude of the torque to be applied in spinning the mangocopter blades")]
	public float SPECIAL_SPIN;

	[Header("Mango Specific Settings")]
	[Tooltip("The limits on the mango's grabber joints")]
	public float HINGE_RANGE;

	protected override void Start() {
		base.Start ();
		audioSource = GetComponent<AudioSource> ();
		grabber = transform.Find ("Left").GetComponent<Grabber> ();
		rbGrabber = grabber.GetComponent<Rigidbody> ();

		secondGrabber = transform.Find ("Right").GetComponent<Grabber> ();
		rbSecondGrabber = secondGrabber.GetComponent<Rigidbody> ();

		/*SPEED = 90f;
		SPECIAL_SPEED = 100f;
		HINGE_RANGE = 15f;
		SPECIAL_LIFT = 10000000f;
		SPECIAL_SPIN = 100000;

		JUMP_STRENGTH = 70000;

		REGEN_RATE = 5;
		GRIP_RATE = -18;
		SPECIAL_RATE = -15;

		KNOCKOUT_REGEN = 25;

		JUMP_COST = 20;

		RESPAWN_TIMER = 4;*/
	}

	protected override void FixedUpdate() {
		base.FixedUpdate();

		if(!dead) {
			if(camera != null && player.stamina > 0) {
				/* MOVEMENT */
				Vector3 forward = Vector3.ProjectOnPlane (camera.transform.right, Vector3.up).normalized;
				Vector3 left = Vector3.ProjectOnPlane (camera.transform.forward, Vector3.up).normalized;

				Debug.DrawRay (rb.position, forward * 100, Color.red, 0.01f, true);
				Debug.DrawRay (rb.position, left * 100, Color.red, 0.01f, true);

				if (!isSpecial) {
					rb.AddTorque (left * pi.GetRotation (PhoneAxis.Y) * SPEED, ForceMode.Acceleration);
					rb.AddTorque (forward * pi.GetRotation (PhoneAxis.X) * -SPEED, ForceMode.Acceleration);
				} else {
					/* MANGOCOPTER LATERIAL MOVEMENT */
					rb.AddForce (forward * pi.GetRotation (PhoneAxis.Y) * -SPECIAL_SPEED, ForceMode.Acceleration);
					rb.AddForce (left * pi.GetRotation (PhoneAxis.X) * -SPECIAL_SPEED, ForceMode.Acceleration);
				}
			}

			/* GRIP CONTROLS */
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.LEFT)) {
					grabber.Grip (true, HINGE_RANGE);
				}

				if (pi.GetTouch (TouchPosition.RIGHT)) {
					secondGrabber.Grip (true, HINGE_RANGE);
				}
			}


			/* MANGOCOPTER CONTROLS */
			isSpecial = false;
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					player.AddStamina (SPECIAL_RATE * Time.deltaTime);

					rb.AddForce (Vector3.up * SPECIAL_LIFT);

					if (Vector3.Angle (transform.up, Vector3.up) < 5) {
						rb.AddTorque (transform.up * SPECIAL_SPIN);
					} else {
						rb.AddTorque (Vector3.Cross (transform.up, Vector3.up) * SPECIAL_SPIN);
					}

					isSpecial = true;

					if (!audioSource.isPlaying) {
						audioSource.Play ();
						stoppedHeliNoise = false;
					}
				}
			}

			if (!isSpecial && audioSource.isPlaying && !stoppedHeliNoise) {
				audioSource.Stop ();
				stoppedHeliNoise = true;
			}
		}
	}

	protected override void Update() {
		base.Update();

		if(!dead) {
			if(player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.LEFT) || pi.GetTouch (TouchPosition.RIGHT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
				}
			}
		}
	}

	protected override bool IsGrabbing(Rigidbody r) {
		return grabber.IsGrabbing(r) || secondGrabber.IsGrabbing(r);
	}
}