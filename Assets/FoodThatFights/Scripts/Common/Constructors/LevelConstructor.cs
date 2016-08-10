using UnityEngine;
using System.Collections.Generic;

public class LevelConstructor : MonoBehaviour {
	public LevelInfo[] levels;

	private Dictionary<string, LevelInfo> slugToLevel = new Dictionary<string, LevelInfo>();

	// Use this for initialization
	void Start () {
		State.SetLevelConstructor(this);
		DontDestroyOnLoad(this.gameObject);
		DontDestroyOnLoad(this);
		
		foreach(LevelInfo c in levels) {
			slugToLevel.Add(c.slug, c);
		}
	}

	public LevelInfo GetInfo(string slug) {
		LevelInfo info = null;
		slugToLevel.TryGetValue(slug, out info);
		return info;
	}


	public string NameFromSlug(string slug) {
		LevelInfo info = GetInfo(slug);
		if(info != null) {
			return info.niceName;
		}

		return "";
	}

	public GameObject PrefabFromSlug(string slug) {
		LevelInfo info = GetInfo(slug);
		if(info != null) {
			return info.gameObject;
		}

		return null;
	}

	public JSONObject GetJSON(string slug) {
		LevelInfo info = GetInfo(slug);
		if(info != null) {
			return info.GetJSON();
		}

		return new JSONObject();
	}
}
