using UnityEngine;

public class Race : GameMode {
    GameObject raceEnd;

    public Race(LevelManager LM, GameObject raceEnd) : base(LM) {
        SHOW_SCORE = false;
        
        this.raceEnd = raceEnd;
        
        GameObject[] go = GameObject.FindGameObjectsWithTag("RaceEnd");
        Vector3 endPosition = go[State.rnd.Next(0, go.Length)].transform.position;
        GameObject end = (GameObject) GameObject.Instantiate(raceEnd, endPosition, Quaternion.identity);
    }

    public override GameObject[] GetSpawns() {
        return GameObject.FindGameObjectsWithTag("RaceStart");
    }
}