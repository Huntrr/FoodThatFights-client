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

	[Header("Special")]
	[Tooltip("The amount of time each ice block lasts before melting")]
	public float iceTimer;

	[Tooltip("How far in front of Chip the ice should spawn")]
	public float iceAmountForward;

	[Tooltip("How far above the ground the ice should spawn")]
	public float iceAmountUp;

	[Tooltip("How quickly Chip can spawn more ice")]
	public float timeBetweenIces;

	[Tooltip("The flat cost to activate ice spawning")]
	public float SPECIAL_COST;

	[Header("Ability Prefabs")]
	[Tooltip("The prefab for the ice that we spawn on Chip's special")]
	public GameObject icePrefab;

	private float timeTilNextIce = 0f;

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

	public override void Update() {
		base.Update ();
		if (!dead && Time.timeScale > 0) {
			if(player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.LEFT) || pi.GetTouch (TouchPosition.RIGHT)) {
					player.AddStamina (GRIP_RATE * Time.deltaTime);
				}
			}

			bool wasSpecial = isSpecial;
			isSpecial = false;
			if (player.stamina > 0) {
				if (pi.GetTouch (TouchPosition.CENTER)) {
					if(!wasSpecial) {
						player.AddStamina(-SPECIAL_COST);
					} else {
						player.AddStamina (SPECIAL_RATE * Time.deltaTime);
					}

					timeTilNextIce -= Time.deltaTime;
					if(timeTilNextIce <= 0) {
						timeTilNextIce = timeBetweenIces;
						Vector3 direction = this.rb.velocity;
						Vector3 forward = Vector3.Cross(transform.right, Vector3.up);
						Vector3 position = this.rb.position + (Vector3.down * (distToGround - iceAmountUp)) + (forward * iceAmountForward);
						GameObject go = (GameObject) Instantiate(icePrefab, position, Quaternion.LookRotation(forward, Vector3.up));
						go.GetComponent<Ice>().SetTimer(iceTimer);
					}

					isSpecial = true;
				}
			}

			if(!isSpecial) {
				timeTilNextIce = 0f;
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