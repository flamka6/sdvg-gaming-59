// DecompilerFi decompiler from Assembly-CSharp.dll class: TOD_Weather
using UnityEngine;

public class TOD_Weather : MonoBehaviour
{
	[Tooltip("Time to fade from one weather type to the other.")]
	public float FadeTime = 10f;

	[Tooltip("Currently selected cloud type.")]
	public TOD_CloudType Clouds;

	[Tooltip("Currently selected weather type.")]
	public TOD_WeatherType Weather;

	private float cloudOpacityDefault;

	private float cloudCoverageDefault;

	private float cloudBrightnessDefault;

	private float atmosphereFogDefault;

	private float atmosphereBrightnessDefault;

	private float cloudOpacity;

	private float cloudCoverage;

	private float cloudBrightness;

	private float atmosphereFog;

	private float atmosphereBrightness;

	private TOD_Sky sky;

	protected void Start()
	{
		sky = GetComponent<TOD_Sky>();
		cloudOpacity = (cloudOpacityDefault = sky.Clouds.Opacity);
		cloudCoverage = (cloudCoverageDefault = sky.Clouds.Coverage);
		cloudBrightness = (cloudBrightnessDefault = sky.Clouds.Brightness);
		atmosphereFog = (atmosphereFogDefault = sky.Atmosphere.Fogginess);
		atmosphereBrightness = (atmosphereBrightnessDefault = sky.Atmosphere.Brightness);
	}

	protected void Update()
	{
		if (Clouds != 0 || Weather != 0)
		{
			switch (Clouds)
			{
			case TOD_CloudType.Custom:
				cloudOpacity = sky.Clouds.Opacity;
				cloudCoverage = sky.Clouds.Coverage;
				break;
			case TOD_CloudType.None:
				cloudOpacity = 0f;
				cloudCoverage = 0f;
				break;
			case TOD_CloudType.Few:
				cloudOpacity = cloudOpacityDefault;
				cloudCoverage = cloudCoverageDefault * 0.5f;
				break;
			case TOD_CloudType.Scattered:
				cloudOpacity = cloudOpacityDefault;
				cloudCoverage = cloudCoverageDefault;
				break;
			case TOD_CloudType.Broken:
				cloudOpacity = cloudOpacityDefault;
				cloudCoverage = cloudCoverageDefault + (1f - cloudCoverageDefault) * 0.5f;
				break;
			case TOD_CloudType.Overcast:
				cloudOpacity = cloudOpacityDefault;
				cloudCoverage = cloudCoverageDefault + (1f - cloudCoverageDefault) * 0.9f;
				break;
			}
			switch (Weather)
			{
			case TOD_WeatherType.Custom:
				cloudBrightness = sky.Clouds.Brightness;
				atmosphereBrightness = sky.Atmosphere.Brightness;
				atmosphereFog = sky.Atmosphere.Fogginess;
				break;
			case TOD_WeatherType.Clear:
				cloudBrightness = cloudBrightnessDefault;
				atmosphereBrightness = atmosphereBrightnessDefault;
				atmosphereFog = atmosphereFogDefault;
				break;
			case TOD_WeatherType.Storm:
				cloudBrightness = cloudBrightnessDefault * 0.3f;
				atmosphereBrightness = atmosphereBrightnessDefault * 0.5f;
				atmosphereFog = 1f;
				break;
			case TOD_WeatherType.Dust:
				cloudBrightness = cloudBrightnessDefault;
				atmosphereBrightness = atmosphereBrightnessDefault;
				atmosphereFog = 0.5f;
				break;
			case TOD_WeatherType.Fog:
				cloudBrightness = cloudBrightnessDefault;
				atmosphereBrightness = atmosphereBrightnessDefault;
				atmosphereFog = 1f;
				break;
			}
			float t = Time.deltaTime / FadeTime;
			sky.Clouds.Opacity = Mathf.Lerp(sky.Clouds.Opacity, cloudOpacity, t);
			sky.Clouds.Coverage = Mathf.Lerp(sky.Clouds.Coverage, cloudCoverage, t);
			sky.Clouds.Brightness = Mathf.Lerp(sky.Clouds.Brightness, cloudBrightness, t);
			sky.Atmosphere.Fogginess = Mathf.Lerp(sky.Atmosphere.Fogginess, atmosphereFog, t);
			sky.Atmosphere.Brightness = Mathf.Lerp(sky.Atmosphere.Brightness, atmosphereBrightness, t);
		}
	}
}
