using UnityEngine;

public class KillPlayer : MonoBehaviour
{
	void OnTriggerEnter(Collider c) {
		Respawnable pc = c.GetComponent<Respawnable> ();

		if (pc != null) {
			pc.TriggerDeath ();
		}
	}
}

