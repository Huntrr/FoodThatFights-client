using UnityEngine;
using System.Collections.Generic;

public class DillCollect : MonoBehaviour {
	[Tooltip("How often points are awarded.")]
	public float timeBetweenPoints;

    [Tooltip("How many players can be awarded a point each turn.")]
	public int maxPlayers;

    [Tooltip("The particle effect to apply to the current owners of the dill.")]
    public ParticleSystem winnerParticles;

    private float timer = 0;

    private HashSet<PlayerController> pcs;

	private Dictionary<PlayerController, ParticleSystem> particles;

	void Start() {
        pcs = new HashSet<PlayerController>();
		particles = new Dictionary<PlayerController, ParticleSystem>();
	}

	// Update is called once per frame
	void Update () {
		timer -= Time.deltaTime;

		if(timer <= 0) {
			timer = timeBetweenPoints;

            if(pcs.Count <= maxPlayers) {
                foreach(PlayerController pc in pcs) {
                    pc.GetPlayer().AddScore(1);

					if(!particles.ContainsKey(pc)) {
						particles.Add(pc, (ParticleSystem) Instantiate(winnerParticles, pc.GetPosition(), Quaternion.identity));
					}
                }

				HashSet<PlayerController> mustRemoves = new HashSet<PlayerController>();
				foreach(KeyValuePair<PlayerController, ParticleSystem> pair in particles) {
					if(!pcs.Contains(pair.Key)) {
						mustRemoves.Add(pair.Key);
						Destroy(pair.Value);
					}
				}

				foreach(PlayerController pc in mustRemoves) {
					particles.Remove(pc);
				}
            } else {
				foreach(KeyValuePair<PlayerController, ParticleSystem> pair in particles) {
					Destroy(pair.Value);
				}

				particles = new Dictionary<PlayerController, ParticleSystem>();
			}
		}

		foreach(KeyValuePair<PlayerController, ParticleSystem> pair in particles) {
			pair.Value.transform.position = pair.Key.GetPosition();
		}
	}

	void OnTriggerEnter(Collider c) {
		PlayerController pc = c.gameObject.GetComponentInParent<PlayerController>();

		if(pc != null) {
			pcs.Add(pc);
		}
	}

    void OnTriggerExit(Collider c) {
		PlayerController pc = c.gameObject.GetComponentInParent<PlayerController>();

		if(pc != null) {
			pcs.Remove(pc);
		}
	}

    void OnTriggerStay(Collider c) {
		PlayerController pc = c.gameObject.GetComponentInParent<PlayerController>();

		if(pc != null) {
			pcs.Add(pc);
		}
	}
}
