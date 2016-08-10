using UnityEngine;
using System.Collections.Generic;

public class CharacterInfo : MonoBehaviour {
	[Tooltip("The character slug. No spaces, all lowercase.")]
	public string slug;

	[Tooltip("A nicely formatted character name.")]
	public string niceName;

	[Tooltip("A nicely formatted representation of what food this is.")]
	public string food;

	public JSONObject GetJSON() {
		Dictionary<string, string> dict = new Dictionary<string, string>();
		dict["slug"] = slug;
		dict["name"] = niceName;
		dict["food"] = food;

		return new JSONObject(dict);
	}

	public override string ToString() {
		return niceName;
	}
}
