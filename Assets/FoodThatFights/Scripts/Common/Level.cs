using System;

public class Level
{
	public string name;
	public int id;
	public string slug = "hotdog";
	public int numCondiments = 6;

	public Level (string name, int id, string slug)
	{
		this.name = name;
		this.id = id;
		this.slug = slug;

		numCondiments = State.rnd.Next (3, 10);
	}

	public override string ToString() {
		return name;
	}
}

