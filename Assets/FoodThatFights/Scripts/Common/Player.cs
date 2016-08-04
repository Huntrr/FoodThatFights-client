using System;
using UnityEngine;

public class Player
{
	public string name;
	public string id;
	public bool host;
	public string slug = "hotdog";

	public PInput input = new PInput();
	public float stamina = 100;
	public float maxStamina = 100;
	public float knockout = 0;
	public int lives;
	public int score;

	public void AddStamina(float amnt) {
		if (knockout <= 0) {
			stamina = Math.Min (maxStamina, Math.Max (0, stamina + amnt));

			if (amnt < 0 && stamina == 0) {
				knockout = State.rnd.Next (3, 8);
			}
		}
	}

	public Player (string name, string id, bool host)
	{
		this.name = name;
		this.id = id;
		this.host = host;
	}
		
	public override string ToString() {
		return name + " (" + slugToName (slug) + ")";
	}

	public string slugToName(string slug) {
		switch (slug) {
		case "hotdog":
			return "Hot Diggity";
			break;

		case "mango":
			return "Mango Tango";
			break;

		case "cheese":
			return "Say Cheese!";
			break;

		case "tots":
			return "Tate";
			break;
		}

		return "undefined";
	}
}

