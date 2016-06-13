using UnityEngine;
using System.Collections;

public class CharacterLoader : MonoBehaviour {
	public GameObject Hotdog;


	public GameObject Load(string slug) {
		switch (slug) {
		case "hotdog":
			return Hotdog;
			break;

		}

		return Hotdog;
	}
}
