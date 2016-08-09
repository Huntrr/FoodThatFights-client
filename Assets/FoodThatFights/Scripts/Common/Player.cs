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
	public Color color;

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
		this.color = RandomColor();
	}

	Color RandomColor() {
		int red = State.rnd.Next(0, 6) * 51;
		int green = State.rnd.Next(0, 6) * 51;
		int blue = State.rnd.Next(0, 6) * 51;
		return new Color(red, green, blue);
	}

	string GetHexColor() {
		string r = ((int)color.r).ToString("x2");
		string g = ((int)color.g).ToString("x2");
		string b = ((int)color.g).ToString("x2");
		return "#" + r + g + b;
	}
		
	public override string ToString() {
		return "<color=" + GetHexColor() + ">" + name + " (" + slugToName (slug) + ")</color>";
	}

	public string GetFormattedName() {
		return "<color=" + GetHexColor() + ">" + name + "</color>";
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

