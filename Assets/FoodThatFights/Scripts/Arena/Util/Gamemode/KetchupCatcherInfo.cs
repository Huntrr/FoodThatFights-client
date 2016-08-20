using UnityEngine;

public class KetchupCatcherInfo : GameModeInfo
{

	public GameObject KetchupPrefab;

	public override GameMode InstantiateGameMode(LevelManager lm) {
		return new KetchupCatcher(lm, KetchupPrefab);
	}
}