using UnityEngine;

public class KetchupCatcher : GameMode {
    GameObject ketchup;
    GameObject[] ketchupSpawns;
    float timer = 0;
    float timerInterval = 10f;

    public KetchupCatcher(LevelManager LM, GameObject ketchup) : base(LM) {
        this.ketchup = ketchup;
        ketchupSpawns = GameObject.FindGameObjectsWithTag("Ketchup");
    }

    public override void Update() {
        timer -= Time.deltaTime;

        if(timer <= 0) {
            timer = timerInterval;

            int numKetchup = State.rnd.Next(1, 4);
            for(int i = 0; i < numKetchup; i++) {
                GameObject.Instantiate(ketchup, GetKetchupSpawn(), Quaternion.identity);
            }
        }
    }

    public Vector3 GetKetchupSpawn() {
        GameObject spawnArea = ketchupSpawns[State.rnd.Next(0, ketchupSpawns.Length)];
        Vector3 localPoint = new Vector3 ();

		Renderer rend = spawnArea.GetComponent<Renderer> ();
		localPoint.x = rend.bounds.min.x + (rend.bounds.max.x - rend.bounds.min.x) * (float) State.rnd.NextDouble();
		localPoint.y = rend.bounds.min.y + (rend.bounds.max.y - rend.bounds.min.y) * (float) State.rnd.NextDouble();
		localPoint.z = rend.bounds.min.z + (rend.bounds.max.z - rend.bounds.min.z) * (float) State.rnd.NextDouble();

		return localPoint;
    }
}