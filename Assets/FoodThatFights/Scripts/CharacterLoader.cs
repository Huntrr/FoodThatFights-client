using UnityEngine;
using System.Collections;

public class CharacterLoader : MonoBehaviour {
	public GameObject Hotdog;
	public GameObject Mango;
	public GameObject Tots;


	public GameObject Load(string slug) {
		switch (slug) {
		case "hotdog":
			return Hotdog;

		case "mango":
			return Mango;

		case "tots":
			return Tots;

		}

		return Hotdog;
	}
}
