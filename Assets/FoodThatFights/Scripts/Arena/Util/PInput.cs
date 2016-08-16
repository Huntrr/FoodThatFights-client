using System;
using UnityEngine;

public class PInput
{
	private Boolean right = false;
	private Boolean left = false;
	private Boolean top = false;
	private Boolean bottom = false;

	private Boolean center = false;
	private Boolean topLeft = false;
	private Boolean topRight = false;
	private Boolean bottomLeft = false;
	private Boolean bottomRight = false;

	private float LR = 0f;
	private float FB = 0f;
	private float dir = 0f;

	private float accelX = 0f;
	private float accelY = 0f;
	private float accelZ = 0f;

	private float alpha = 0f;
	private float beta = 0f;
	private float gamma = 0f;

	private float interval = 0f;

	public const float MAX_ROTATION = 60f;
	public const float MIN_ROTATION = 3.5f;
	public const float LINEARITY = 0.65f; // 1 = totally linear control, 0 = totally cubic (0.3-0.4 is approximately square)

	public void UpdateControls(JSONObject diff) {
		//Debug.Log("GOT UPDATE: " + diff.ToString());
		for(int i = 0; i < diff.list.Count; i++){
			string key = (string)diff.keys[i];
			JSONObject j = (JSONObject)diff.list[i];

			switch (key) {
			case "up":
				top = j.b;
				break;

			case "down":
				bottom = j.b;
				break;

			case "left":
				left = j.b;
				break;

			case "right":
				right = j.b;
				break;

			case "center":
				center = j.b;
				break;

			case "topLeft":
				topLeft = j.b;
				break;

			case "topRight":
				topRight = j.b;
				break;

			case "bottomLeft":
				bottomLeft = j.b;
				break;

			case "bottomRight":
				bottomRight = j.b;
				break;

			case "tiltLR":
				if(Mathf.Abs(j.n) <= MAX_ROTATION) {
					LR = j.n;
				}
				break;

			case "tiltFB":
				if(Mathf.Abs(j.n) <= MAX_ROTATION) {
					FB = j.n;
				}
				break;

			case "dir":
				dir = j.n;
				break;

			case "acceleration":
				accelX = j.GetField ("x").n;
				accelY = j.GetField ("y").n;
				accelZ = j.GetField ("z").n;
				break;

			case "rotation":
				alpha = j.GetField ("alpha").n;
				beta = j.GetField ("beta").n;
				gamma = j.GetField ("gamma").n;
				break;

			case "interval":
				interval = j.n;
				break;

			}
		}
	}

	public virtual Boolean GetTouch(TouchPosition tp) {
		switch (tp) {
		case TouchPosition.RIGHT:
			return right;

		case TouchPosition.LEFT:
			return left;

		case TouchPosition.TOP:
			return top;

		case TouchPosition.BOTTOM:
			return bottom;

		case TouchPosition.CENTER:
			return center;

		case TouchPosition.TOP_LEFT:
			return topLeft;

		case TouchPosition.TOP_RIGHT:
			return topRight;

		case TouchPosition.BOTTOM_RIGHT:
			return bottomRight;

		case TouchPosition.BOTTOM_LEFT:
			return bottomLeft;
		}

		return false;
	}

	public virtual float GetRotation(PhoneAxis a) {
		// assumes phone is sideways (y is axis from left edge to right edge, x is axis from top to bottom, z is from phone out)
		switch (a) {
		case PhoneAxis.X:
			return LR;

		case PhoneAxis.Y:
			return FB;

		case PhoneAxis.Z:
			return dir;
		}

		return 0f;
	}

	public virtual float GetAcceleration(PhoneAxis a) {
		// assumes phone is sideways (y is axis from left edge to right edge, x is axis from top to bottom, z is from phone out)
		switch (a) {
		case PhoneAxis.X:
			return accelY;

		case PhoneAxis.Y:
			return accelX;

		case PhoneAxis.Z:
			return accelZ;
		}

		return 0f;
	}

	public virtual float GetMagnitude() {
		return (float) Math.Sqrt(accelX * accelX + accelY * accelY + accelZ * accelZ);
	}
}

public enum TouchPosition {
	LEFT, RIGHT, TOP, BOTTOM, CENTER, TOP_LEFT, TOP_RIGHT, BOTTOM_LEFT, BOTTOM_RIGHT
}

public enum PhoneAxis {
	X, Y, Z
}

