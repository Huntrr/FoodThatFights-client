using System;
using UnityEngine;

public class CondimentLoader : MonoBehaviour
{
	public GameObject Plate;
	public GameObject SaltShaker;
	public GameObject Fork;
	public GameObject Knife;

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
		int num = State.rnd.Next (0, 4);

		switch (num) {
		case 0:
			return Plate;

		case 1:
			return SaltShaker;

		case 2:
			return Fork;

		case 3:
			return Knife;

		}

		return SaltShaker;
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

