using UnityEngine;

public class KillPlayer : MonoBehaviour
{
	void OnTriggerEnter(Collider c) {
		PlayerController pc = c.GetComponent<PlayerController> ();

		if (pc != null) {
			pc.KillPlayer ();
		}
	}
}

