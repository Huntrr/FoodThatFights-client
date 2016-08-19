using UnityEngine;
using System.Collections.Generic;

public class LevelInfo : MonoBehaviour {

	[Tooltip("The level slug. No spaces, all lowercase.")]
	public string slug;

	[Tooltip("A nicely formatted level name.")]
	public string niceName;

	[Tooltip("The minimum number of condiments to spawn in the level")]
	public int minimumCondiments;
	[Tooltip("The maximum number of condiments to spawn in the level")]
	public int maximumCondiments;

	[Tooltip("The height of the kill plane in the positive y direction")]
	public int minY;

	[Tooltip("The height of the kill plane in the negative y direction")]
	public int maxY;

	[Tooltip("The distance of the kill plane in the x and z directions")]
	public int maxXZ;

	
	public JSONObject GetJSON() {
		Dictionary<string, string> dict = new Dictionary<string, string>();
		dict["slug"] = slug;
		dict["name"] = niceName;

		return new JSONObject(dict);
	}

	public override string ToString() {
		return niceName;
	}

	public int GetNumCondiments() {
		return State.rnd.Next(minimumCondiments, maximumCondiments + 1);
	}
}
