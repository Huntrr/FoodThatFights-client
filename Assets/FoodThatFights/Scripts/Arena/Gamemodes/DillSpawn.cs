using UnityEngine;

public class DillSpawn : Respawnable {
    private float timer = 1f;
    bool needUnfreeze = false;

    protected override void Start() {
        base.Start();

        Debug.Log("Respawn dill");
        TriggerDeath();
    }

    public override void TriggerDeath() {
        base.TriggerDeath();
        timer = 1f;
        needUnfreeze = true;
    }

    public override void Update() {
        if(timer > 0) {
            timer -= Time.deltaTime;
        } else {
            if(needUnfreeze) {
                needUnfreeze = false;
                Play();
            }
        }
    }
}