using UnityEngine;

public class KingOfTheDill : GameMode {
    GameObject dill;
    float startTimer = 2f;

    bool done = false;

    public KingOfTheDill(LevelManager LM, GameObject dill) : base(LM) {
        this.dill = dill;
    }

    public override void Update() {
        if(startTimer <= 0) {
            if(!done) {
                done = true;
                GameObject go = (GameObject) GameObject.Instantiate(dill, Vector3.zero, Quaternion.identity);
                go.GetComponent<Respawnable>().TriggerDeath();
            }
        } else {
            startTimer -= Time.deltaTime;
        }
    }
}