using UnityEngine;

public class GameMode {
    protected LevelManager LM;

    public bool SHOW_SCORE = true;
    public bool COUNT_DEAD_PLAYER_SCORES = true;
	public bool TEAM_SCORING = true;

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

    public virtual void OnPlayerDeath(PlayerController pc) {

    }
}