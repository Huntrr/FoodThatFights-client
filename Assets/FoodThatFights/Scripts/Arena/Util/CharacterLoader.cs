using UnityEngine;
using System.Collections;

public class CharacterLoader : MonoBehaviour {
	public GameObject Hotdog;
	public GameObject Mango;
	public GameObject Tots;
	public GameObject Cheese;


	public GameObject Load(string slug) {
		switch (slug) {
		case "hotdog":
			return Hotdog;

		case "mango":
			return Mango;

		case "tots":
			return Tots;

		case "cheese":
			return Cheese;

		}

		return Hotdog;
	}
}
