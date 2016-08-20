using UnityEngine;

public class RaceInfo : GameModeInfo
{

	public GameObject RaceFinishPrefab;

	public override GameMode InstantiateGameMode(LevelManager lm) {
		return new Race(lm, RaceFinishPrefab);
	}
}