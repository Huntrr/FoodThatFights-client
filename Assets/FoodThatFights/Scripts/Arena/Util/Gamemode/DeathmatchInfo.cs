using UnityEngine;

public class DeathmatchInfo : GameModeInfo
{

	public override GameMode InstantiateGameMode(LevelManager lm) {
		return new Deathmatch(lm);
	}
}