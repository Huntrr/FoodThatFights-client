using System;
using UnityEngine;

public class CondimentLoader : MonoBehaviour
{
	public GameObject[] condiments;

	private GameObject[] spawns;

	void Start() {
		spawns = GameObject.FindGameObjectsWithTag ("Condiment");
	}

	public void SpawnCondiments() {
		SpawnCondiments (State.level.numCondiments);
	}

	public void SpawnCondiments(int num) {
		spawns = GameObject.FindGameObjectsWithTag ("Condiment");
		for (int i = 0; i < num; i++) {
			Instantiate (RandomCondiment ()).transform.position = RandomPosition();
		}
	}

	GameObject RandomCondiment() {
		return condiments[State.rnd.Next(0, condiments.Length)];
	}

	Vector3 RandomPosition() {
		GameObject spawn = spawns [State.rnd.Next (0, spawns.Length)];
		Vector3 localPoint = new Vector3 ();

		Renderer rend = spawn.GetComponent<Renderer> ();
		localPoint.x = rend.bounds.min.x + (rend.bounds.max.x - rend.bounds.min.x) * (float) State.rnd.NextDouble();
		localPoint.y = rend.bounds.min.y + (rend.bounds.max.y - rend.bounds.min.y) * (float) State.rnd.NextDouble();
		localPoint.z = spawn.transform.position.z;

		return localPoint;
	}
}

