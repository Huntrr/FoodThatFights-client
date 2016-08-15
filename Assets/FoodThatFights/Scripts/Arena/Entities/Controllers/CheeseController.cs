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

	Rigidbody stringRb = null;

	[Header("Movement")]
	[Tooltip("A multiplier on the amount of force applied to the cheese corners on movement")]
	public float FORCE_MULTIPLIER; // multiplier for the amount of speed to torque the cheese with

	[Tooltip("A multiplier on the amount of speed applied in swinging when cheese string is active")]
	public float SPECIAL_SPEED;

	[Tooltip("The flat cost paid on the activation of cheese string")]
	public float SPECIAL_COST;

	[Header("Prefabs")]
	public GameObject CheeseStringPrefab;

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

		/*
		FORCE_MULTIPLIER = 500f;

		JUMP_STRENGTH = 100000;

		REGEN_RATE = 5;
		GRIP_RATE = -18;
		SPECIAL_RATE = -10;

		KNOCKOUT_REGEN = 25;

		JUMP_COST = 20;

		RESPAWN_TIMER = 4;
		*/
	}

	protected override void FixedUpdate() {
		base.FixedUpdate();
		
		if(!dead && Time.timeScale > 0) {
			/* MOVEMENT */
			if(camera != null && player.stamina > 0) {
				if (!isSpecial) {
					Vector3 outAxis = Vector3.ProjectOnPlane (camera.transform.forward * -1, Vector3.up).normalized;
					Vector3 acrossAxis = Vector3.ProjectOnPlane (camera.transform.right, Vector3.up).normalized;

					HandleMotion (pi.GetRotation (PhoneAxis.Y), outAxis);
					HandleMotion (pi.GetRotation (PhoneAxis.X), acrossAxis);
				} else {
					/* MANGOCOPTER LATERIAL MOVEMENT adapted to cheese*/
					Vector3 forward = Vector3.ProjectOnPlane (camera.transform.right, Vector3.up).normalized;
					Vector3 left = Vector3.ProjectOnPlane (camera.transform.forward, Vector3.up).normalized;

					rb.AddForce (forward * pi.GetRotation (PhoneAxis.Y) * -SPECIAL_SPEED, ForceMode.Acceleration);
					rb.AddForce (left * pi.GetRotation (PhoneAxis.X) * -SPECIAL_SPEED, ForceMode.Acceleration);
				}
			}

			/* GRABBERS */
			if (player.stamina > 0) {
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
			}
		}
	}

	protected override void LateUpdate() {
		base.LateUpdate();

		UIObj.transform.position = transform.position + Vector3.up * 4f;
	}

	public override void Update() {
		base.Update ();
		if (!dead && Time.timeScale > 0) {
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.LEFT) || pi.GetTouch (TouchPosition.RIGHT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
				}
			}


			isSpecial = false;
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					isSpecial = true;
					player.AddStamina (SPECIAL_RATE * Time.deltaTime);
					if (stringRb == null) {
						// make string!
						audioSource.PlayOneShot(audioSource.clip);
						player.AddStamina(-SPECIAL_COST); // subtract 15 on start of use
						RaycastHit[] hits;

						float size = 300f;
						Rigidbody hitRb = null;
						hits = Physics.RaycastAll (rb.position, Vector3.up, 300f);
						if (hits.Length > 0) {
							RaycastHit hit = hits [0];
							size = hit.distance;
							for (int i = 0; i < hits.Length; i++) {
								if (!rb.Equals (hits [i].rigidbody) && hits [i].distance < hit.distance) {
									hit = hits [i];
								}
							}

							if (!rb.Equals (hit.rigidbody)) {
								size = hit.distance;
								hitRb = hit.rigidbody;
							}
						}
							
						Vector3 pos = new Vector3 (rb.position.x, rb.position.y, rb.position.z);
						stringRb = ((GameObject)Instantiate (CheeseStringPrefab, pos, Quaternion.identity)).GetComponent<Rigidbody> ();
						stringRb.transform.localScale = new Vector3 (1, size, 1);
						ConfigurableJoint cj = stringRb.gameObject.AddComponent<ConfigurableJoint> ();
						cj.autoConfigureConnectedAnchor = true;
						cj.xMotion = ConfigurableJointMotion.Locked;
						cj.yMotion = ConfigurableJointMotion.Locked;
						cj.zMotion = ConfigurableJointMotion.Locked;
						cj.angularXMotion = ConfigurableJointMotion.Free;
						cj.angularZMotion = ConfigurableJointMotion.Free;
						cj.angularYMotion = ConfigurableJointMotion.Free;
						//cj.projectionMode = JointProjectionMode.PositionAndRotation;
						//cj.projectionDistance = 0f;
						cj.autoConfigureConnectedAnchor = true;
						if (hitRb == null) {
							cj.anchor = new Vector3 (0, 1, 0);
						} else {
							cj.anchor = new Vector3 (0, 1, 0);
							cj.connectedBody = hitRb;
						}


						cj = stringRb.gameObject.AddComponent<ConfigurableJoint> ();
						cj.xMotion = ConfigurableJointMotion.Locked;
						cj.yMotion = ConfigurableJointMotion.Locked;
						cj.zMotion = ConfigurableJointMotion.Locked;
						cj.angularXMotion = ConfigurableJointMotion.Free;
						cj.angularZMotion = ConfigurableJointMotion.Free;
						cj.angularYMotion = ConfigurableJointMotion.Free;
						//cj.projectionMode = JointProjectionMode.PositionAndRotation;
						//cj.projectionDistance = 0f;
						cj.connectedBody = rb;
						cj.autoConfigureConnectedAnchor = true;
					}
				}
			}

			if (isSpecial == false && stringRb != null) {
				Destroy (stringRb.gameObject);
				stringRb = null;
			}


		}
	}
		

	void HandleMotion(float magnitude, Vector3 axis) {
		Vector3 rotateAxis = ClosestAxis (axis);

		Debug.DrawRay (transform.position, rotateAxis * 20, Color.red, 0.1f);

		//rb.AddTorque (rotateAxis * magnitude * -100 * Time.deltaTime, ForceMode.Acceleration);

		float multiplier = FORCE_MULTIPLIER;
		ForceCorner (TRrb, rotateAxis, magnitude, multiplier);
		ForceCorner (TLrb, rotateAxis, magnitude, multiplier);
		ForceCorner (BRrb, rotateAxis, magnitude, multiplier);
		ForceCorner (BLrb, rotateAxis, magnitude, multiplier);
	}


	protected override bool IsGrabbing(Rigidbody r) {
		return TLg.IsGrabbing(r) || TRg.IsGrabbing(r) || BLg.IsGrabbing(r) || BRg.IsGrabbing(r);
	}

}