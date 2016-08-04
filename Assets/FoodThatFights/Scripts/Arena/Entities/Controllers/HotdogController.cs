using UnityEngine;
using System.Collections;

public class HotdogController : PlayerController {
	Grabber left;
	Rigidbody rbLeft;

	Grabber right;
	Rigidbody rbRight;

	ParticleSystem ketchup;

	bool isSpecial = false;

	protected float SPECIAL_SPEED = 70000f;
	protected float FORCE_MULTIPLIER = 400f;
	protected float TORQUE_MULTIPLIER = 1600f;

	protected override void Start() {
		base.Start ();
		left = transform.Find ("Left").GetComponent<Grabber> ();
		rbLeft = left.GetComponent<Rigidbody> ();

		right = transform.Find ("Right").GetComponent<Grabber> ();
		rbRight = right.GetComponent<Rigidbody> ();

		ketchup = right.transform.Find ("Ketch").GetComponent<ParticleSystem> ();

		TORQUE_MULTIPLIER = 1600f;
		FORCE_MULTIPLIER = 400f;
		SPECIAL_SPEED = 70000f;

		JUMP_STRENGTH = 800000;

		REGEN_RATE = 5;
		GRIP_RATE = -18;
		SPECIAL_RATE = -15;

		KNOCKOUT_REGEN = 25;

		JUMP_COST = 20;

		RESPAWN_TIMER = 4;
	}

	protected override void Update() {
		base.Update ();

		if (!dead) {
			if (Camera.current != null) {
				/*Vector3 lp = Camera.current.WorldToScreenPoint (left.transform.position);
				Vector3 rp = Camera.current.WorldToScreenPoint (right.transform.position);

				Vector3 rotateAxis = -1 * Vector3.Cross (transform.forward, Vector3.up).normalized * (lp.x > rp.x ? -1 : 1);
				Vector3 forceAxis = 1 * Vector3.Cross (transform.forward, rotateAxis).normalized;

				if (player.stamina > 0) {

					Debug.DrawRay (rbRight.position, forceAxis * pi.GetRotation (PhoneAxis.Y) * 10, Color.red, 0.1f, true);
					Debug.DrawRay (rbLeft.position, forceAxis * pi.GetRotation (PhoneAxis.Y) * -10, Color.red, 0.1f, true);
					Debug.DrawRay (rb.position, rotateAxis * pi.GetRotation (PhoneAxis.Y) * 10, Color.red, 0.1f, true);

					if (!isSpecial || true) {
						rbRight.AddForce (forceAxis * pi.GetRotation (PhoneAxis.Y) * 3500000000 * Time.deltaTime, ForceMode.Acceleration);
						rbLeft.AddForce (forceAxis * pi.GetRotation (PhoneAxis.Y) * -3500000000 * Time.deltaTime, ForceMode.Acceleration);

						//rb.AddForce (Vector3.up * pi.GetRotation (PhoneAxis.Y) * 15);
						rb.AddTorque (transform.forward * pi.GetRotation (PhoneAxis.X) * 1700000 * Time.deltaTime, ForceMode.Acceleration);
						rbLeft.AddTorque (transform.forward * pi.GetRotation (PhoneAxis.X) * 1700000 * Time.deltaTime, ForceMode.Acceleration);
						rbRight.AddTorque (transform.forward * pi.GetRotation (PhoneAxis.X) * 1700000 * Time.deltaTime, ForceMode.Acceleration);

					}
				}
				*/

				Vector3 outAxis = Vector3.ProjectOnPlane (Camera.current.transform.forward * -1, Vector3.up).normalized;
				Vector3 acrossAxis = Vector3.ProjectOnPlane (Camera.current.transform.right, Vector3.up).normalized;

				if (player.stamina > 0) {
					HandleMotion (pi.GetRotation (PhoneAxis.Y), outAxis);
					HandleMotion (pi.GetRotation (PhoneAxis.X), acrossAxis);
				}
				
			}

			if (player.stamina >= 3) {
				if (pi.GetTouch (TouchPosition.LEFT)) {
					left.Grip ();
				}

				if (pi.GetTouch (TouchPosition.RIGHT)) {
					right.Grip ();
				}

				if (pi.GetTouch (TouchPosition.LEFT) || pi.GetTouch (TouchPosition.RIGHT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
				}
			}


			bool animateKetchup = false;
			isSpecial = false;
			if (player.stamina > 10) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					rb.AddForce (transform.forward * SPECIAL_SPEED * Time.deltaTime);
					player.AddStamina (SPECIAL_RATE * Time.deltaTime);
					animateKetchup = true;
					isSpecial = true;
				}
			}

			if (animateKetchup && !ketchup.isPlaying) {
				ketchup.Play ();
				ketchup.GetComponent<ParticleSystemRenderer> ().enabled = true;
			} else if (!animateKetchup && ketchup.isPlaying) {
				ketchup.Stop ();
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
}