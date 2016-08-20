using UnityEngine;
using System.Collections.Generic;

public class GameModeInfo : MonoBehaviour {
    [Tooltip("The slug. No spaces, all lowercase.")]
	public string slug = "default";

	[Tooltip("A nicely formatted name.")]
	public string niceName = "None";

	[Tooltip("A abbreviated name.")]
	public string abbrevName = "N/A";
	
	public JSONObject GetJSON() {
		Dictionary<string, string> dict = new Dictionary<string, string>();
		dict["slug"] = slug;
		dict["name"] = niceName;

		return new JSONObject(dict);
	}

	public override string ToString() {
		return niceName;
	}

    public virtual GameMode InstantiateGameMode(LevelManager lm) {
        return new GameMode(lm);
    }

}