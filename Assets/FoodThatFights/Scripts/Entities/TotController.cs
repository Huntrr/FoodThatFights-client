using UnityEngine;
using System.Collections;

public class TotController : PlayerController {
	public Bomb TL_prefab;
	public Bomb TR_prefab;
	public Bomb BL_prefab;
	public Bomb BR_prefab;

	Bomb TL = null;
	Bomb TR = null;
	Bomb BL = null;
	Bomb BR = null;

	protected override void Start() {
		base.Start ();

		JUMP_STRENGTH = 350000;
		JUMP_COST = 20;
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
					rb.AddTorque (left * pi.GetRotation (PhoneAxis.Y) * 80f * Time.deltaTime, ForceMode.Acceleration);
					rb.AddTorque (forward * pi.GetRotation (PhoneAxis.X) * -80f * Time.deltaTime, ForceMode.Acceleration);
				}

			}


			if (player.stamina > 10) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					// explode all bombs
				}

				// place and explode bombs!!
			}
		}
	}
}