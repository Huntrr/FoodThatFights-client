using UnityEngine;
using System.Collections;

public class LevelLoader : MonoBehaviour {
	public GameObject RoundTable;


	public GameObject Load(string slug) {
		switch (slug) {
		case "round":
			return RoundTable;
			break;

		}

		return RoundTable;
	}
}