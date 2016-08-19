using UnityEngine;
using System.Collections;

public class TotController : PlayerController {

	[Header("Movement")]
	[Tooltip("A multiplier on the torque applied to the tater tot during regular rolling movement")]
	public float SPEED;

	[Header("Tot Bombs")]
	[Tooltip("The stamina cost of exploding one tot bomb")]
	public float EXPLODE_COST;

	[Header("Bomb Prefabs")]
	public Bomb TL_prefab;
	public Bomb TR_prefab;
	public Bomb BL_prefab;
	public Bomb BR_prefab;

	Bomb TL = null;
	Bomb TR = null;
	Bomb BL = null;
	Bomb BR = null;

	bool centerPressed = false;
	bool TLpressed = false;
	bool TRpressed = false;
	bool BRpressed = false;
	bool BLpressed = false;


	protected override void Start() {
		base.Start ();

		/*SPEED = 80f;
	
		JUMP_STRENGTH = 290000;

		REGEN_RATE = 5;
		GRIP_RATE = -8;
		SPECIAL_RATE = -15;
		EXPLODE_COST = -5;

		KNOCKOUT_REGEN = 25;

		JUMP_COST = 20;

		RESPAWN_TIMER = 4;*/

	}

	protected override void FixedUpdate() {
		base.FixedUpdate();

		if(!dead && Time.timeScale > 0) {
			/* MOVEMENT */
			if(player.stamina > 0 && camera != null) {
				Vector3 forward = Vector3.ProjectOnPlane (camera.transform.right, Vector3.up).normalized;
				Vector3 left = Vector3.ProjectOnPlane (camera.transform.forward, Vector3.up).normalized;

				Debug.DrawRay (rb.position, forward * 100, Color.red, 0.01f, true);
				Debug.DrawRay (rb.position, left * 100, Color.red, 0.01f, true);

				rb.AddTorque (left * pi.GetRotation (PhoneAxis.Y) * SPEED, ForceMode.Acceleration);
				rb.AddTorque (forward * pi.GetRotation (PhoneAxis.X) * -SPEED, ForceMode.Acceleration);
			}


			/* TOT BOMBS */
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					// explode all bombs
					if (!centerPressed) {
						AttemptExplode (ref TR);
						AttemptExplode (ref TL);
						AttemptExplode (ref BR);
						AttemptExplode (ref BL);
					}
					centerPressed = true;
				} else {
					centerPressed = false;
				}

				PlaceOrExplode (ref TR, ref TRpressed, TouchPosition.TOP_RIGHT, TR_prefab, 2f);
				PlaceOrExplode (ref TL, ref TLpressed, TouchPosition.TOP_LEFT, TL_prefab, 0f);
				PlaceOrExplode (ref BR, ref BRpressed, TouchPosition.BOTTOM_RIGHT, BR_prefab, 2f);
				PlaceOrExplode (ref BL, ref BLpressed, TouchPosition.BOTTOM_LEFT, BL_prefab, -1f);


				// place and explode bombs!!
			} else {
				centerPressed = false;
				BLpressed = false;
				BRpressed = false;
				TLpressed = false;
				TRpressed = false;
			}
		}
	}

	void AttemptExplode(ref Bomb b) {
		if(b != null) {
			b.Explode ();
			b = null;
		}
	}

	public override void TriggerDeath() {
		base.TriggerDeath();

		if(TL != null) {
			Destroy(TL.gameObject);
			TL = null;
		}

		if(TR != null) {
			Destroy(TR.gameObject);
			TR = null;
		}

		if(BR != null) {
			Destroy(BR.gameObject);
			BR = null;
		}

		if(BL != null) {
			Destroy(BL.gameObject);
			BL = null;
		}
	}

	void PlaceOrExplode(ref Bomb b, ref bool toggle, TouchPosition tp, Bomb prefab, float throwMultiplier) {
		if (pi.GetTouch (tp)) {
			if (!toggle) {
				if (b != null) {
					b.Explode ();
					b = null;
					player.AddStamina (EXPLODE_COST);
				} else {
					// jump a bit and drop bomb
					player.AddStamina (SPECIAL_RATE);
					if (IsGrounded ()) {
						b = (Bomb)Instantiate (prefab, rb.position + (Vector3.up * (distToGround + 1f)), Quaternion.Euler (Vector3.up));
						b.GetComponent<Rigidbody> ().velocity = rb.velocity * throwMultiplier;
					} else {
						b = (Bomb)Instantiate (prefab, rb.position - (Vector3.up * (distToGround + 1f)), Quaternion.Euler (Vector3.up));
						b.GetComponent<Rigidbody> ().velocity = rb.velocity * throwMultiplier;
					}
				}
			}
			toggle = true;
		} else {
			toggle = false;
		}
	}
}