using UnityEngine;

public class Respawnable : MonoBehaviour {

    protected LevelManager levelManager;
    protected GameObject[] respawns;

    private bool readyToDie = false;

	public float MIN_Y = -500f;
	public float MAX_Y = 1000f;
	public float MAX_LATERAL = 5000f;
    
    protected virtual void Start() {
        levelManager = GameObject.Find("Scripts").GetComponent<LevelManager>();
	
        Debug.Log("LEVEL MANAGER: " + levelManager);
        respawns = levelManager.gameMode.GetSpawns();
        Debug.Log("SPAWNS: " + respawns);
        readyToDie = true;

		LevelInfo li = levelManager.GetLevelInfo();
		if(li != null) {
			MIN_Y = li.minY;
			MAX_Y = li.maxY;
			MAX_LATERAL = li.maxXZ;

			Debug.Log("Set miny: " + MIN_Y + " | maxy: " + MAX_Y + " | maxxz: " + MAX_LATERAL);
		}
    }

    public virtual void TriggerDeath() {
        if(readyToDie) {
            Rigidbody rigbod = GetComponent<Rigidbody>();
            Freeze();
            if(rigbod != null) {
                rigbod.MovePosition(GetSpawn());
            }
            //Play();
        }
    }

	public virtual void Update() {
		Rigidbody rb = GetComponent<Rigidbody>();

		if(rb != null) {
			if(rb.position.y < MIN_Y || rb.position.y > MAX_Y) {
				TriggerDeath();
			}

			if(Mathf.Abs(rb.position.x) > MAX_LATERAL || Mathf.Abs(rb.position.z) > MAX_LATERAL) {
				TriggerDeath();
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

    protected Vector3 GetSpawn() {
		GameObject spawn = respawns [State.rnd.Next (0, respawns.Length)];
		Vector3 localPoint = new Vector3 ();

		Renderer rend = spawn.GetComponent<Renderer> ();
		localPoint.x = rend.bounds.min.x + (rend.bounds.max.x - rend.bounds.min.x) * (float) State.rnd.NextDouble();
		localPoint.y = rend.bounds.min.y + (rend.bounds.max.y - rend.bounds.min.y) * (float) State.rnd.NextDouble();
		localPoint.z = spawn.transform.position.z;

		Debug.Log ("SPAWN AT " + localPoint.ToString ());
		return localPoint;
	}
}