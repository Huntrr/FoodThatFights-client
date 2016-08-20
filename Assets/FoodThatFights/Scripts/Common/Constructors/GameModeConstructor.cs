using UnityEngine;
using System.Collections.Generic;

public class GameModeConstructor : MonoBehaviour {
    public GameModeInfo[] modes;
	
	private Dictionary<string, GameModeInfo> slugToInfo = new Dictionary<string, GameModeInfo>();


	// Use this for initialization
	void Start () {
		State.SetGameModeConstructor(this);
		DontDestroyOnLoad(this.gameObject);
		DontDestroyOnLoad(this);

		foreach(GameModeInfo c in modes) {
			slugToInfo.Add(c.slug, c);
		}
	}

	public GameModeInfo GetInfo(string slug) {
		GameModeInfo info = null;
		slugToInfo.TryGetValue(slug, out info);
		if(info == null && modes.Length > 0) {
			return modes[0];
		}
		return info;
	}

	public JSONObject GetJSON(string slug) {
		GameModeInfo info = GetInfo(slug);
		if(info != null) {
			return info.GetJSON();
		}

		return new JSONObject();
	}
}