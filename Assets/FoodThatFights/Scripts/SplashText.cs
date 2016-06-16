using System;
using UnityEngine.UI;
using UnityEngine;
using System.IO;
using System.Collections.Generic;


public class SplashText : MonoBehaviour
{

	public TextAsset textFile;
	public Text splashText;

	void Start ()
	{
		string text = textFile.text;  //this is the content as string
		string[] splashes = text.Split('\n');
		string pick = "";
		do {
			pick = splashes [State.rnd.Next (0, splashes.Length)];
		} while(pick.Equals (""));
		Debug.Log (pick);
		splashText.text = pick;
	}
}

