using UnityEngine;
using System.Collections;

public class CharacterLoader : MonoBehaviour {
	public GameObject Hotdog;
	public GameObject Mango;


	public GameObject Load(string slug) {
		switch (slug) {
		case "hotdog":
			return Hotdog;

		case "mango":
			return Mango;

		}

		return Hotdog;
	}
}
