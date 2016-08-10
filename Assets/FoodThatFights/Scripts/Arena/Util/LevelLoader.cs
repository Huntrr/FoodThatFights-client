using UnityEngine;

/* adapter for whatever level loading system i decide to use today */
public class LevelLoader : MonoBehaviour {
	public GameObject Load(string slug) {
		return State.levelConstructor.GetInfo(slug).gameObject;
	}
}