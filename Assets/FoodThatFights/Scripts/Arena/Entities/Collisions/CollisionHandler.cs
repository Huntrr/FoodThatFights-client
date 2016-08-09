using UnityEngine;
using System.Collections;

public class CollisionHandler : MonoBehaviour {
	Rigidbody rb;
	// Use this for initialization
	void Start () {
		rb = GetComponent<Rigidbody> ();
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnCollisionEnter(Collision c) {
		
		if (rb != null) {
			ThumpHandler th = GetComponentInParent<ThumpHandler> ();
			if (th != null) {
				th.TriggerCollision (rb, c);
			}
		}
	}
}
