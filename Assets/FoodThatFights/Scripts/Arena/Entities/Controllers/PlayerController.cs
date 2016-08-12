using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour {
	[Header("UI")]
	public Canvas UI;

	[Header("Generic Player Settings")]
	[Tooltip("The rate (per second) at which stamina regenerates naturally")]
	public float REGEN_RATE;

	[Tooltip("A flat amount of stamina restored when the player gets up from a knockout")]
	public float KNOCKOUT_REGEN;

	[Space(20)]
	[Tooltip("The rate (per second) at which stamina depletes while gripping any number of objects")]
	public float GRIP_RATE;

	[Tooltip("The rate (per second) at which stamina depletes while using this character's special move")]
	public float SPECIAL_RATE;

	[Space(20)]
	[Tooltip("The flat amount of stamina deducted each time the player tries to jump")]
	public float JUMP_COST;
	[Tooltip("A multiplier on the upward force applied to the player during a jump")]
	public int JUMP_STRENGTH;

	[Space(20)]
	[Tooltip("The number of seconds it takes this character to revive after a death")]
	public float RESPAWN_TIMER;

	protected Canvas UIObj = null;
	private Text UIName;
	private Text UILives;
	private Slider UIStamina;
	private SliderColor UIFill;

	protected Camera camera;

	protected Player player;
	protected PInput pi;

	private GameObject[] respawns;

	protected Rigidbody rb;

	[HideInInspector]
	public bool totallyWasted = false;

	private float respawnTimer = 0;
	protected bool dead = false;

	protected float distToGround;

	private LevelManager levelManager;
	protected AudioSource audioSource;

	public void SetLevelManager(LevelManager m) {
		levelManager = m;
	}

	public void SetCamera(Camera c) {
		camera = c;
	}

	public void SetPlayer(Player p) {
		player = p;
		pi = p.GetAdjustedInput();

		if (UIObj == null) {
			UIObj = (Canvas)Instantiate (UI);
			UIName = UIObj.transform.Find ("Name").GetComponent<Text> ();
			UIStamina = UIObj.transform.Find ("Slider").GetComponent<Slider> ();
			UILives = UIObj.transform.Find ("Lives").GetComponent<Text> ();
			UIFill = UIObj.GetComponent<SliderColor> (); 

			UIFill.SetAlpha (0.25f);
		}

		UIName.text = p.GetFormattedName();
	}

	public void SetDistToGround(float dist) {
		distToGround = dist;
	}

	protected virtual void Start() {
		camera = GameObject.FindGameObjectWithTag ("Camera").GetComponent<Camera> ();
		Debug.Log ("SPAWN PLAYER");
		distToGround = GetComponent<Collider> ().bounds.extents.y;
	
		audioSource = GetComponent<AudioSource> ();
		audioSource.volume = Options.SfxVolume;

		rb = GetComponent<Rigidbody> ();

		respawns = GameObject.FindGameObjectsWithTag ("Respawn");
		for (int i = 0; i < respawns.Length; i++) {
			Color c = respawns [i].GetComponent<Renderer> ().material.color;
			c.a = 0;
			respawns [i].GetComponent<Renderer> ().material.color = c;
		}

		rb.isKinematic = true;
		transform.position = GetSpawn();
		rb.isKinematic = false;
	}

	Vector3 GetSpawn() {
		GameObject spawn = respawns [State.rnd.Next (0, respawns.Length)];
		Vector3 localPoint = new Vector3 ();

		Renderer rend = spawn.GetComponent<Renderer> ();
		localPoint.x = rend.bounds.min.x + (rend.bounds.max.x - rend.bounds.min.x) * (float) State.rnd.NextDouble();
		localPoint.y = rend.bounds.min.y + (rend.bounds.max.y - rend.bounds.min.y) * (float) State.rnd.NextDouble();
		localPoint.z = spawn.transform.position.z;

		Debug.Log ("SPAWN AT " + localPoint.ToString ());
		return localPoint;
	}

	protected virtual void LateUpdate() {
		if(!dead && Time.timeScale > 0) {
			UILives.text = "\u2665" + player.lives;
			UIStamina.value = (float)player.stamina / (float)player.maxStamina;
			UIObj.transform.position = transform.position + Vector3.up * distToGround * 4;
			if (camera != null) {
				Vector3 v = camera.transform.position - transform.position;
				v.x = v.z = 0.0f;
				UIObj.transform.LookAt (camera.transform.position - v); 
				UIObj.transform.Rotate (0, 180, 0);
			}
		}
	}

	protected virtual void FixedUpdate() {
		if(!dead && Time.timeScale > 0) {
			if (player.stamina >= JUMP_COST && pi.GetMagnitude() > 6 && IsGrounded()) {
				rb.AddForce (new Vector3 (0, JUMP_STRENGTH, 0), ForceMode.Acceleration);
				player.AddStamina (-JUMP_COST);
			}
		} else {
			if (respawnTimer <= 0) {
				/*rb.isKinematic = true;
				player.stamina = player.maxStamina;
				transform.position = GetSpawn ();
				Play ();
				rb.MovePosition (GetSpawn ());
				dead = false;*/
				levelManager.SpawnPlayer(player, false);
				Destroy(UIObj.gameObject);
				Destroy(this.gameObject);
			}
		}
	}
		
	protected virtual void Update() {
		audioSource.volume = Options.SfxVolume;
		
		if (!dead && Time.timeScale > 0) {
			if (player.knockout <= 0) {
				player.AddStamina (REGEN_RATE * Time.deltaTime);
			} else {
				player.knockout -= Time.deltaTime;

				if (player.knockout < 0) {
					player.AddStamina (KNOCKOUT_REGEN);
				}
			}


			if (player.stamina <= 10) {
				UIFill.Color (Color.red);
			} else if (player.stamina == player.maxStamina) {
				UIFill.Color (Color.green);
			} else {
				UIFill.Color (Color.cyan);
			}
		} else {
			respawnTimer -= Time.deltaTime;
		}
	}

	protected bool IsGrounded() {
		return Physics.Raycast (transform.position, -1 * Vector3.up, distToGround + 0.2f);
	}

	public bool IsDead() {
		return dead;
	}

	public void KillPlayer() {
		if (player != null && rb != null && !dead) {
			player.lives -= 1;
			player.score--;

			dead = true;
			if (player.lives <= 0) {
				player.lives = 0;
				totallyWasted = true;
				gameObject.SetActive (false);
				Freeze ();

				if (State.lastLoser == null) {
					State.lastLoser = player;
				}
			} else {
				respawnTimer = RESPAWN_TIMER;
				Freeze ();
			}

			if (levelManager != null) {
				if (levelManager.PlayersLeft () <= 1 || (levelManager.TeamsLeft() <= 1 && State.teams)) {
					levelManager.EndGame ();
				}
			}
		}
	}

	public void Freeze() {
		KillVelocity(transform, true);
	}

	public void Play() {
		KillVelocity (transform, false);
	}

	public void KillVelocity(Transform root, bool kinematic) {
		Rigidbody rb = root.GetComponent<Rigidbody> ();
		if (rb != null) {
			rb.velocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
			rb.isKinematic = kinematic;
		}

		foreach (Transform child in root) {
			KillVelocity (child, kinematic);
		}
	}
		
	public void ForceCorner(Rigidbody corner, Vector3 rotateAxis, float magnitude, float multiplier, float torqueMultiplier = 0) {
		if (Mathf.Abs (torqueMultiplier) < 0.00001f) {
			torqueMultiplier = multiplier;
		}

		Vector3 point = corner.position;
		Vector3 origin = transform.position;

		Vector3 offsetRay = point - origin;

		//if offsetRay and rotateAxis are "close", then torque the rigidbody
		float THRESHOLD = 25f; // probably too much
		if (Mathf.Abs (Vector3.Angle (rotateAxis, offsetRay)) < THRESHOLD || Mathf.Abs (Vector3.Angle (rotateAxis, -offsetRay)) < THRESHOLD) {
			corner.AddTorque (rotateAxis.normalized * magnitude * -torqueMultiplier, ForceMode.Acceleration);
		} else {
			// otherwise add a force along the normal
			Vector3 normal = Vector3.Cross(offsetRay, rotateAxis).normalized;
			Debug.DrawRay (corner.position, normal * 20, Color.green, 0.1f);
			corner.AddForce (normal * magnitude * multiplier);
		}
	}

	public Vector3 ClosestAxis(Vector3 a) {
		float closestDeg;
		Vector3 closest;

		Vector3[] axes = new Vector3[] {
			transform.up,
			-transform.up,
			transform.right,
			-transform.right,
			transform.forward,
			-transform.forward
		};

		closest = axes [0];
		closestDeg = Mathf.Abs (Vector3.Angle (a, axes [0]));
		for (int i = 0; i < axes.Length; i++) {
			float next = Mathf.Abs (Vector3.Angle (a, axes [i]));
			if (next < closestDeg) {
				closestDeg = next;
				closest = axes [i];
			}
		}

		return closest;
	}

	protected virtual bool IsGrabbing(Rigidbody r) {
		return false;
	}

	public void TriggerCollision(Rigidbody thisRb, Collision c) {
		if (!c.gameObject.CompareTag ("Bomb") && !IsGrabbing(c.rigidbody)) {
			// already guaranteed we need to take damage. figure out how much
			float intensity = Mathf.Abs(c.rigidbody.velocity.magnitude - rb.velocity.magnitude) * 1.25f;

			Debug.Log ("attempted intensity: " + intensity);
			intensity = Mathf.Clamp (intensity, 0, 80);
			player.AddStamina (-intensity * State.GetDamagePercent ());
		}
	}
}