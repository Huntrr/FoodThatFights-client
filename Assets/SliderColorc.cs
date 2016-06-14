using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SliderColorc : MonoBehaviour {

	public Image i;
	public Image b;
	private float alpha = 1;

	public void Color(Color c) {
		c.a = alpha;
		if (!c.Equals (i.color)) {
			i.color = c;
		}
	}

	public void SetAlpha(float f) {
		alpha = f;
		Color c = i.color;
		c.a = f;
		i.color = c;

		c = b.color;
		c.a = f;
		b.color = c;
	}
}
