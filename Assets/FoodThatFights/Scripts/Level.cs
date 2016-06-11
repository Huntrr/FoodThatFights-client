using System;

public class Level
{
	public string name;
	public int id;
	public string slug = "hotdog";

	public Level (string name, int id, string slug)
	{
		this.name = name;
		this.id = id;
		this.slug = slug;
	}

	public override string ToString() {
		return name;
	}
}

