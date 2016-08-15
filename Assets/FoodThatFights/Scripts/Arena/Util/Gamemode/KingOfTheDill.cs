using UnityEngine;

public class KingOfTheDill : GameMode {
    GameObject dill;


    public KingOfTheDill(LevelManager LM, GameObject dill) : base(LM) {
        this.dill = dill;
    }

    public override void AllCharactersLoaded() {
        GameObject.Instantiate(dill, Vector3.zero - Vector3.down * 1000, Quaternion.identity);
    }
}