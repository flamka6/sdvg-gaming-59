// DecompilerFi decompiler from Assembly-CSharp.dll class: Climate
using System;
using UnityEngine;

public class Climate : SingletonComponent<Climate>
{
	[Serializable]
	public class ClimateParameters
	{
		public AnimationCurve Temperature;

		public float Fogginess;

		public float SunSize = 1f;

		public float CloudOpacity = 1f;

		public float CloudCoverage = 0.5f;

		[Horizontal(4)]
		public Float4 WindStrength;

		[Horizontal(4)]
		public Float4 AerialDensity;

		[Horizontal(4)]
		public Float4 FogDensity;

		[Horizontal(4)]
		public Color4 FogColor;

		[Horizontal(4)]
		public Texture2D4 LUT;
	}

	public class Value4<T>
	{
		public T Dawn;

		public T Noon;

		public T Dusk;

		public T Night;

		public float FindBlendParameters(float hour, out T src, out T dst)
		{
			if (hour > 18.5f)
			{
				hour -= 24f;
			}
			float num = 0f;
			if (hour < 5f)
			{
				src = Night;
				dst = Dawn;
				num = 4.5f;
			}
			else if (hour < 7.5f)
			{
				src = Dawn;
				dst = Noon;
				num = 7f;
			}
			else if (hour < 16.5f)
			{
				src = Noon;
				dst = Dusk;
				num = 16f;
			}
			else if (hour < 19f)
			{
				src = Dusk;
				dst = Night;
				num = 18.5f;
			}
			else
			{
				src = Night;
				dst = Dawn;
				num = 4.5f;
			}
			return Mathf.InverseLerp(num - 0.5f, num + 0.5f, hour);
		}
	}

	[Serializable]
	public class Float4 : Value4<float>
	{
	}

	[Serializable]
	public class Color4 : Value4<Color>
	{
	}

	[Serializable]
	public class Texture2D4 : Value4<Texture2D>
	{
	}

	private const float fadeHour = 0.5f;

	private const float dawnHour = 4.5f;

	private const float noonHour = 7f;

	private const float duskHour = 16f;

	private const float nightHour = 18.5f;

	private const float defaultTemp = 15f;

	public float BlendingSpeed = 1f;

	public ClimateParameters Arid;

	public ClimateParameters Temperate;

	public ClimateParameters Tundra;

	public ClimateParameters Arctic;

	private ClimateParameters[] climates;

	private Camera cam;

	private AmplifyColorEffect amplifyColor;

	private TOD_Scattering scattering;

	private WindZone windZone;

	private BlendTexture lut;

	private BlendTexture lut1;

	private BlendTexture lut2;

	private BlendTexture lut12;

	protected void Start()
	{
		if (!(cam = MainCamera.mainCamera))
		{
			UnityEngine.Debug.LogError("'Main Camera' not found.");
			base.enabled = false;
			return;
		}
		if (!(amplifyColor = cam.GetComponent<AmplifyColorEffect>()))
		{
			UnityEngine.Debug.LogError("'Amplify Color' not found.");
			base.enabled = false;
			return;
		}
		if (!(scattering = cam.GetComponent<TOD_Scattering>()))
		{
			UnityEngine.Debug.LogError("'Scattering' not found.");
			base.enabled = false;
			return;
		}
		if (!(windZone = UnityEngine.Object.FindObjectOfType<WindZone>()))
		{
			UnityEngine.Debug.LogError("'Wind Zone' not found.");
			base.enabled = false;
			return;
		}
		lut = new BlendTexture(1024, 32);
		lut1 = new BlendTexture(1024, 32);
		lut2 = new BlendTexture(1024, 32);
		lut12 = new BlendTexture(1024, 32);
	}

	protected void OnDestroy()
	{
		if (lut != null)
		{
			lut.Dispose();
		}
		if (lut1 != null)
		{
			lut1.Dispose();
		}
		if (lut2 != null)
		{
			lut2.Dispose();
		}
		if (lut12 != null)
		{
			lut12.Dispose();
		}
	}

	protected void Update()
	{
		if ((bool)TerrainMeta.BiomeMap && (bool)TOD_Sky.Instance)
		{
			ClimateParameters src;
			ClimateParameters dst;
			float num = FindBlendParameters(cam.transform.position, out src, out dst);
			float hour = TOD_Sky.Instance.Cycle.Hour;
			float num2 = (!LoadingScreen.isOpen) ? (BlendingSpeed * Time.deltaTime) : 1f;
			TOD_Sky.Instance.Atmosphere.Fogginess = Mathf.Lerp(TOD_Sky.Instance.Atmosphere.Fogginess, Mathf.Lerp(src.Fogginess, dst.Fogginess, num), num2);
			TOD_Sky.Instance.Sun.MeshSize = Mathf.Lerp(TOD_Sky.Instance.Sun.MeshSize, Mathf.Lerp(src.SunSize, dst.SunSize, num), num2);
			TOD_Sky.Instance.Clouds.Opacity = Mathf.Lerp(TOD_Sky.Instance.Clouds.Opacity, Mathf.Lerp(src.CloudOpacity, dst.CloudOpacity, num), num2);
			TOD_Sky.Instance.Clouds.Coverage = Mathf.Lerp(TOD_Sky.Instance.Clouds.Coverage, Mathf.Lerp(src.CloudCoverage, dst.CloudCoverage, num), num2);
			float src2;
			float dst2;
			float t = src.FogDensity.FindBlendParameters(hour, out src2, out dst2);
			RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, Mathf.Lerp(src2, dst2, t), num2);
			Color src3;
			Color dst3;
			float t2 = src.FogColor.FindBlendParameters(hour, out src3, out dst3);
			RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, TOD_Sky.Instance.LightColor.grayscale * Color.Lerp(src3, dst3, t2), num2);
			float src4;
			float dst4;
			float t3 = src.AerialDensity.FindBlendParameters(hour, out src4, out dst4);
			scattering.GlobalDensity = Mathf.Lerp(scattering.GlobalDensity, Mathf.Lerp(src4, dst4, t3), num2);
			float src5;
			float dst5;
			float t4 = src.WindStrength.FindBlendParameters(hour, out src5, out dst5);
			windZone.windMain = Mathf.Lerp(windZone.windMain, Mathf.Lerp(src5, dst5, t4), num2);
			float alpha = src.LUT.FindBlendParameters(hour, out Texture2D src6, out Texture2D dst6);
			lut1.Blend(src6, dst6, alpha);
			alpha = dst.LUT.FindBlendParameters(hour, out src6, out dst6);
			lut2.Blend(src6, dst6, alpha);
			lut12.Blend(lut1, lut2, num);
			lut.Blend(lut, lut12, num2);
			amplifyColor.LutTexture = lut;
			amplifyColor.LutBlendTexture = null;
			amplifyColor.BlendAmount = 0f;
		}
	}

	private float GetTemperateureAtPos(Vector3 pos)
	{
		if (!TOD_Sky.Instance)
		{
			return 15f;
		}
		ClimateParameters src;
		ClimateParameters dst;
		float t = FindBlendParameters(pos, out src, out dst);
		if (src == null || dst == null)
		{
			return 15f;
		}
		float hour = TOD_Sky.Instance.Cycle.Hour;
		float from = src.Temperature.Evaluate(hour);
		float to = dst.Temperature.Evaluate(hour);
		return Mathf.Lerp(from, to, t);
	}

	public static float GetTemperatureAt(Vector3 pos)
	{
		if (!SingletonComponent<Climate>.Instance)
		{
			return 15f;
		}
		return SingletonComponent<Climate>.Instance.GetTemperateureAtPos(pos);
	}

	private float FindBlendParameters(Vector3 pos, out ClimateParameters src, out ClimateParameters dst)
	{
		if (climates == null)
		{
			climates = new ClimateParameters[4]
			{
				Arid,
				Temperate,
				Tundra,
				Arctic
			};
		}
		if (TerrainMeta.BiomeMap == null)
		{
			src = null;
			dst = null;
			return 0.5f;
		}
		int biomeMaxType = TerrainMeta.BiomeMap.GetBiomeMaxType(pos);
		int biomeMaxType2 = TerrainMeta.BiomeMap.GetBiomeMaxType(pos, ~biomeMaxType);
		src = climates[TerrainBiome.TypeToIndex(biomeMaxType)];
		dst = climates[TerrainBiome.TypeToIndex(biomeMaxType2)];
		return TerrainMeta.BiomeMap.GetBiome(pos, biomeMaxType2);
	}
}
