using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class OptionsMenu : MonoBehaviour {
	public Slider masterVolume;
	public Slider musicVolume;
	public Slider sfxVolume;

	public Dropdown quality;
	public Dropdown resolution;
	public Toggle fullscreen;

	public Toggle antialiasing;
	public Toggle bloom;
	public Toggle blur;

	private Resolution[] reses;

	// Use this for initialization
	void Start () {
		reses = Screen.resolutions;

		masterVolume.value = Options.MasterVolume * masterVolume.maxValue;
		masterVolume.onValueChanged.AddListener ((val) => {
			Debug.Log("Setting master to: " + (val / masterVolume.maxValue));
			Options.MasterVolume = val / masterVolume.maxValue;
		});

		musicVolume.value = Options.MusicVolume * musicVolume.maxValue;
		musicVolume.onValueChanged.AddListener ((val) => {
			Debug.Log("Setting music to: " + (val / musicVolume.maxValue));
			Options.MusicVolume = val / musicVolume.maxValue;
		});

		sfxVolume.value = Options.SfxVolume * sfxVolume.maxValue;
		sfxVolume.onValueChanged.AddListener ((val) => {
			Debug.Log("Setting sfx to: " + (val / sfxVolume.maxValue));
			Options.SfxVolume = val / sfxVolume.maxValue;
		});


		quality.ClearOptions();
		List<Dropdown.OptionData> list = new List<Dropdown.OptionData>();
		foreach(string s in QualitySettings.names) {
			list.Add(new Dropdown.OptionData(s));
		}
		quality.AddOptions(list);

		string qualityOption = Options.Quality;
		for(int i = 0; i < quality.options.Count; i++) {
			if(quality.options[i].text.Equals(qualityOption)) {
				quality.value = i;
			}
		}
		quality.onValueChanged.AddListener((val) => {
			Debug.Log("Setting quality to: " + quality.options[val].text);
			Options.Quality = quality.options[val].text;
		});

		resolution.ClearOptions();
		list = new List<Dropdown.OptionData>();
		foreach(Resolution r in reses) {
			list.Add(new Dropdown.OptionData(r.width.ToString() + " x " + r.height.ToString()));
		}
		resolution.AddOptions(list);

		Resolution resOption = Options.Resol;
		for(int i = 0; i < resolution.options.Count; i++) {
			if(reses[i].Equals(resOption)) {
				resolution.value = i;
			}
		}
		resolution.onValueChanged.AddListener((val) => {
			Debug.Log("Setting resolution to: " + reses[val].ToString());
			Options.Resol = reses[val];
		});

		fullscreen.isOn = Options.Fullscreen;
		fullscreen.onValueChanged.AddListener((val) => {
			Debug.Log("Setting fullscreen to: " + val);
			Options.Fullscreen = val;
		});

		antialiasing.isOn = Options.Antialiasing;
		antialiasing.onValueChanged.AddListener((val) => {
			Debug.Log("Setting antialiasing to: " + val);
			Options.Antialiasing = val;
		});

		bloom.isOn = Options.Bloom;
		bloom.onValueChanged.AddListener((val) => {
			Debug.Log("Setting bloom to: " + val);
			Options.Bloom = val;
		});

		blur.isOn = Options.Blur;
		blur.onValueChanged.AddListener((val) => {
			Debug.Log("Setting blur to: " + val);
			Options.Blur = val;
		});
	}
}
