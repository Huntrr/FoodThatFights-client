using UnityEngine;
using System.Collections;

public class HotdogController : PlayerController {
	Grabber left;
	Rigidbody rbLeft;

	Grabber right;
	Rigidbody rbRight;

	ParticleSystem ketchup;

	AudioSource audioSource;

	bool isSpecial = false;

	[Header("Movement")]
	[Tooltip("A multiplier on the amount of force applied to the hotdog ends on movement")]
	public float FORCE_MULTIPLIER;

	[Tooltip("A multiplier on the amount of torque applied to the hotdog center on movement")]
	public float TORQUE_MULTIPLIER;

	[Header("Ketchup Cannon")]
	[Tooltip("The amount of force applied on the hotdog by the ketchup thruster")]
	public float SPECIAL_SPEED;

	Vector3 flyDirection = Vector3.zero;

	protected override void Start() {
		base.Start ();

		audioSource = GetComponent<AudioSource> ();
		left = transform.Find ("Left").GetComponent<Grabber> ();
		rbLeft = left.GetComponent<Rigidbody> ();

		right = transform.Find ("Right").GetComponent<Grabber> ();
		rbRight = right.GetComponent<Rigidbody> ();

		ketchup = right.transform.Find ("Ketch").GetComponent<ParticleSystem> ();

		/*TORQUE_MULTIPLIER = 1600f;
		FORCE_MULTIPLIER = 400f;
		SPECIAL_SPEED = 90000f;

		JUMP_STRENGTH = 800000;

		REGEN_RATE = 5;
		GRIP_RATE = -18;
		SPECIAL_RATE = -15;

		KNOCKOUT_REGEN = 25;

		JUMP_COST = 20;

		RESPAWN_TIMER = 4;*/
	}

	protected override void FixedUpdate() {
		base.FixedUpdate();

		if(!dead && Time.timeScale > 0) {
			/* MOVEMENT CONTROLS */
			if (camera != null && player.stamina > 0 && flyDirection.magnitude < 1f) {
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


			/* KETCHUP CANNON */
			if(isSpecial && flyDirection.magnitude >= 0.5f) {
				rbLeft.AddForce (flyDirection);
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

			bool animateKetchup = false;
			isSpecial = false;
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					if (flyDirection.magnitude < 1f) {
						flyDirection = transform.forward * SPECIAL_SPEED;
						KillVelocity (transform, false);
					}
					rbLeft.AddForce (flyDirection);
					player.AddStamina (SPECIAL_RATE * Time.deltaTime);
					animateKetchup = true;
					isSpecial = true;
				}
			}

			if (!isSpecial) {
				flyDirection = Vector3.zero;
			}

			if (animateKetchup && !ketchup.isPlaying) {
				ketchup.Play ();
				audioSource.Play ();
				ketchup.GetComponent<ParticleSystemRenderer> ().enabled = true;
			} else if (!animateKetchup && ketchup.isPlaying) {
				ketchup.Stop ();
				audioSource.Stop ();
				ketchup.Clear ();
				ketchup.GetComponent<ParticleSystemRenderer> ().enabled = false;
			}
		}
	}

	void HandleMotion(float magnitude, Vector3 axis) {
		Vector3 rotateAxis = ClosestAxis (axis);

		Debug.DrawRay (transform.position, rotateAxis * 20, Color.red, 0.1f);

		float torqueMultipler = TORQUE_MULTIPLIER;
		//rb.AddTorque (rotateAxis * magnitude * 1000 * Time.deltaTime, ForceMode.Acceleration);

		float multiplier = FORCE_MULTIPLIER;
		ForceCorner (rbLeft, rotateAxis, magnitude, multiplier, torqueMultipler);
		ForceCorner (rbRight, rotateAxis, magnitude, multiplier, torqueMultipler);
		/* for ice cream sandwich, ForceCorner around the camera `axis` instead of around `rotateAxis` */
	}

	protected override bool IsGrabbing(Rigidbody r) {
		return left.IsGrabbing(r) || right.IsGrabbing(r);
	}

}