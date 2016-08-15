using UnityEngine;

public class GameMode {
    protected LevelManager LM;

    public GameMode(LevelManager LM) {
        this.LM = LM;
    }

    public virtual void Update() {

    }

    public virtual void AllCharactersLoaded() {
        
    }

    public virtual GameObject[] GetSpawns() {
        return GameObject.FindGameObjectsWithTag ("Respawn");
    }
}