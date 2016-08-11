using UnityEngine;

public class Options {
	private static float masterVolume;
	public static float MasterVolume
	{
		get {
			return masterVolume;
		}
		set {
			masterVolume = value;
			PlayerPrefs.SetFloat("master volume", value);
			AudioListener.volume = value;
		}
	}

	private static float musicVolume;
	public static float MusicVolume
	{
		get {
			return musicVolume;
		}
		set {
			musicVolume = value;
			PlayerPrefs.SetFloat("music volume", value);
		}
	}

	private static float sfxVolume;
	public static float SfxVolume
	{
		get {
			return sfxVolume;
		}
		set {
			sfxVolume = value;
			PlayerPrefs.SetFloat("sfx volume", value);
		}
	}

	private static string quality;
	public static string Quality
	{
		get {
			return quality;
		}
		set {
			quality = value;
			PlayerPrefs.SetString("quality", value);

			string[] names = QualitySettings.names;

			#if UNITY_EDITOR
			// set the PlayMode to stop
			#else
			for(int i = 0; i < names.Length; i++) {
				if(names[i].Equals(value)) {
					QualitySettings.SetQualityLevel(i, true);
				}
			}			
			#endif 
			
		}
	}

	private static Resolution resol;
	public static Resolution Resol
	{
		get {
			return resol;
		}
		set {
			resol = value;
			PlayerPrefs.SetInt("resolution x", (int) value.width);
			PlayerPrefs.SetInt("resolution y", (int) value.height);

			#if UNITY_EDITOR
			// set the PlayMode to stop
			#else
			Screen.SetResolution(value.width, value.height, Fullscreen);
			#endif 
			
		}
	}

	private static bool fullscreen;
	public static bool Fullscreen
	{
		get {
			return fullscreen;
		}
		set {
			fullscreen = value;
			PlayerPrefs.SetInt("fullscreen", value ? 1 : 0);

			#if UNITY_EDITOR
			// set the PlayMode to stop
			#else
			Screen.fullScreen = value;
			#endif 
		}
	}

	private static bool antialiasing;
	public static bool Antialiasing
	{
		get {
			return antialiasing;
		}
		set {
			antialiasing = value;
			PlayerPrefs.SetInt("antialiasing", value ? 1 : 0);
		}
	}

	private static bool bloom;
	public static bool Bloom
	{
		get {
			return bloom;
		}
		set {
			bloom = value;
			PlayerPrefs.SetInt("bloom", value ? 1 : 0);
		}
	}

	private static bool blur;
	public static bool Blur
	{
		get {
			return blur;
		}
		set {
			blur = value;
			PlayerPrefs.SetInt("blur", value ? 1 : 0);
		}
	}

	static Options() {
		MasterVolume = PlayerPrefs.GetFloat("master volume", 1.0f);
		MusicVolume = PlayerPrefs.GetFloat("music volume", 0.5f);
		SfxVolume = PlayerPrefs.GetFloat("sfx volume", 0.8f);

		Quality = PlayerPrefs.GetString("quality", "Good");
		Resolution temp = Screen.currentResolution;
		temp.width = PlayerPrefs.GetInt("resolution x", Screen.currentResolution.width);
		temp.height = PlayerPrefs.GetInt("resolution y", Screen.currentResolution.height);
		Resol = temp;

		Fullscreen = PlayerPrefs.GetInt("fullscreen", 1) == 1;
		Antialiasing = PlayerPrefs.GetInt("antialiasing", 1) == 1;
		Bloom = PlayerPrefs.GetInt("bloom", 1) == 1;

		Blur = PlayerPrefs.GetInt("blur", 1) == 1;
	}
}
