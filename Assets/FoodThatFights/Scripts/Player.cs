using System;

public class Player
{
	public string name;
	public string id;
	public bool host;
	public string slug = "hotdog";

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

