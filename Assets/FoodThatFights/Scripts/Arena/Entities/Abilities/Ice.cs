using UnityEngine;

public class Ice : MonoBehaviour
{
	private float deathTimer = 5f;

	void Start () {
		
	}
    
    public void SetTimer(float t) {
        deathTimer = t;
    }

	public void Update() {
        deathTimer -= Time.deltaTime;

        if(deathTimer <= 0) {
            Destroy(this.gameObject);
        }
    }
}

