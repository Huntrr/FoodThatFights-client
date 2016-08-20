using UnityEngine;

public class KingOfTheDillInfo : GameModeInfo
{

	public GameObject PicklePrefab;

	public override GameMode InstantiateGameMode(LevelManager lm) {
		return new KingOfTheDill(lm, PicklePrefab);
	}
}