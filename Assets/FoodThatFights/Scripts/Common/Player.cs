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
	private int score;
	public string color;

	public void AddStamina(float amnt) {
		if (knockout <= 0) {
			stamina = Math.Min (maxStamina, Math.Max (0, stamina + amnt));

			if (amnt < 0 && stamina == 0) {
				knockout = State.rnd.Next (5, 12);
			}
		}
	}

	public void SetScore(int amnt) {
		score = amnt;
		if(State.teams) {
			State.SetTeamScore(color);
		}
	}

	public void AddScore(int amnt) {
		SetScore(score + amnt);
	}

	public int GetScore() {
		return score;
	}

	public Player (string name, string id, bool host, string color)
	{
		this.name = name;
		this.id = id;
		this.host = host;
		this.color = color;
	}

	public PInput GetAdjustedInput() {
		return new PInputAdjusted(input);
	}
	
	Color RandomColor() {
		int red = State.rnd.Next(0, 6) * 51;
		int green = State.rnd.Next(0, 6) * 51;
		int blue = State.rnd.Next(0, 6) * 51;
		return new Color(red, green, blue);
	}

	string GetHexColor(Color c) {
		string r = ((int)c.r).ToString("x2");
		string g = ((int)c.g).ToString("x2");
		string b = ((int)c.g).ToString("x2");
		return "#" + r + g + b;
	}
		
	public override string ToString() {
		return "<color=" + color.ToLower() + ">" + (host ? "<b><i>@</i></b>" : "") + name + " (" + State.characterConstructor.NameFromSlug(slug) + ")</color>";
	}

	public string GetFormattedName() {
		return "<color=" + color.ToLower() + ">" + name + "</color>";
	}

	public string FormatAsWinner() {
		if(State.teams) {
			return "<color=" + color.ToLower() + ">" + color.ToUpper() + " TEAM</color>";
		} else {
			return GetFormattedName();
		}
	}
}

