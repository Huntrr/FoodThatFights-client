using UnityEngine;

public class CharacterLoader : MonoBehaviour {
	public GameObject Load(string slug) {
		return State.characterConstructor.GetInfo(slug).gameObject;
	}
}
