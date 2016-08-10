using UnityEngine;
using System.Collections.Generic;

public class CharacterConstructor : MonoBehaviour {
	public CharacterInfo[] characters;
	
	private Dictionary<string, CharacterInfo> slugToChar = new Dictionary<string, CharacterInfo>();


	// Use this for initialization
	void Start () {
		State.SetCharacterConstructor(this);
		DontDestroyOnLoad(this.gameObject);
		DontDestroyOnLoad(this);

		foreach(CharacterInfo c in characters) {
			slugToChar.Add(c.slug, c);
		}
	}

	public CharacterInfo GetInfo(string slug) {
		CharacterInfo info = null;
		slugToChar.TryGetValue(slug, out info);
		return info;
	}


	public string NameFromSlug(string slug) {
		CharacterInfo info = GetInfo(slug);
		if(info != null) {
			return info.niceName;
		}

		return "";
	}

	public GameObject PrefabFromSlug(string slug) {
		CharacterInfo info = GetInfo(slug);
		if(info != null) {
			return info.gameObject;
		}

		return null;
	}

	public JSONObject GetJSON(string slug) {
		CharacterInfo info = GetInfo(slug);
		if(info != null) {
			return info.GetJSON();
		}

		return new JSONObject();
	}
}
