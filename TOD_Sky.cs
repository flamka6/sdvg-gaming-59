// DecompilerFi decompiler from Assembly-CSharp.dll class: TOD_Sky
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(TOD_Resources))]
[RequireComponent(typeof(TOD_Components))]
[ExecuteInEditMode]
public class TOD_Sky : MonoBehaviour
{
	private const int TOD_SAMPLES = 2;

	private const float pi = (float)Math.PI;

	private const float tau = (float)Math.PI * 2f;

	private static List<TOD_Sky> instances = new List<TOD_Sky>();

	private int probeRenderID = -1;

	public TOD_ColorSpaceType ColorSpace;

	public TOD_ColorRangeType ColorRange;

	public TOD_SkyQualityType SkyQuality;

	public TOD_CloudQualityType CloudQuality = TOD_CloudQualityType.High;

	public TOD_MeshQualityType MeshQuality = TOD_MeshQualityType.High;

	public TOD_StarQualityType StarQuality = TOD_StarQualityType.High;

	public TOD_CycleParameters Cycle;

	public TOD_WorldParameters World;

	public TOD_AtmosphereParameters Atmosphere;

	public TOD_DayParameters Day;

	public TOD_NightParameters Night;

	public TOD_SunParameters Sun;

	public TOD_MoonParameters Moon;

	public TOD_StarParameters Stars;

	public TOD_CloudParameters Clouds;

	public TOD_LightParameters Light;

	public TOD_FogParameters Fog;

	public TOD_AmbientParameters Ambient;

	public TOD_ReflectionParameters Reflection;

	private float timeSinceLightUpdate = float.MaxValue;

	private float timeSinceAmbientUpdate = float.MaxValue;

	private float timeSinceReflectionUpdate = float.MaxValue;

	private Vector3 kBetaMie;

	private Vector4 kSun;

	private Vector4 k4PI;

	private Vector4 kRadius;

	private Vector4 kScale;

	public static List<TOD_Sky> Instances => instances;

	public static TOD_Sky Instance => (instances.Count != 0) ? instances[instances.Count - 1] : null;

	public bool Initialized
	{
		get;
		private set;
	}

	public bool Headless => Camera.allCamerasCount == 0;

	public TOD_Components Components
	{
		get;
		private set;
	}

	public TOD_Resources Resources
	{
		get;
		private set;
	}

	public bool IsDay
	{
		get;
		private set;
	}

	public bool IsNight
	{
		get;
		private set;
	}

	public float Radius
	{
		get
		{
			Vector3 lossyScale = Components.DomeTransform.lossyScale;
			return lossyScale.y;
		}
	}

	public float Diameter
	{
		get
		{
			Vector3 lossyScale = Components.DomeTransform.lossyScale;
			return lossyScale.y * 2f;
		}
	}

	public float LerpValue
	{
		get;
		private set;
	}

	public float SunZenith
	{
		get;
		private set;
	}

	public float MoonZenith
	{
		get;
		private set;
	}

	public float LightZenith => Mathf.Min(SunZenith, MoonZenith);

	public float LightIntensity => Components.LightSource.intensity;

	public float SkyBrightness
	{
		get;
		private set;
	}

	public float CloudBrightness
	{
		get;
		private set;
	}

	public Vector3 SunDirection
	{
		get;
		private set;
	}

	public Vector3 MoonDirection
	{
		get;
		private set;
	}

	public Vector3 LightDirection
	{
		get;
		private set;
	}

	public Vector3 LocalSunDirection
	{
		get;
		private set;
	}

	public Vector3 LocalMoonDirection
	{
		get;
		private set;
	}

	public Vector3 LocalLightDirection
	{
		get;
		private set;
	}

	public Color SunLightColor
	{
		get;
		private set;
	}

	public Color MoonLightColor
	{
		get;
		private set;
	}

	public Color LightColor => Components.LightSource.color;

	public Color SunRayColor
	{
		get;
		private set;
	}

	public Color MoonRayColor
	{
		get;
		private set;
	}

	public Color RayColor
	{
		get;
		private set;
	}

	public Color SunSkyColor
	{
		get;
		private set;
	}

	public Color MoonSkyColor
	{
		get;
		private set;
	}

	public Color SunMeshColor
	{
		get;
		private set;
	}

	public Color MoonMeshColor
	{
		get;
		private set;
	}

	public Color CloudColor
	{
		get;
		private set;
	}

	public Color GroundColor
	{
		get;
		private set;
	}

	public Color AmbientColor
	{
		get;
		private set;
	}

	public Color MoonHaloColor
	{
		get;
		private set;
	}

	public ReflectionProbe Probe
	{
		get;
		private set;
	}

	public Vector3 OrbitalToUnity(float radius, float theta, float phi)
	{
		float num = Mathf.Sin(theta);
		float num2 = Mathf.Cos(theta);
		float num3 = Mathf.Sin(phi);
		float num4 = Mathf.Cos(phi);
		Vector3 result = default(Vector3);
		result.z = radius * num * num4;
		result.y = radius * num2;
		result.x = radius * num * num3;
		return result;
	}

	public Vector3 OrbitalToLocal(float theta, float phi)
	{
		float num = Mathf.Sin(theta);
		float y = Mathf.Cos(theta);
		float num2 = Mathf.Sin(phi);
		float num3 = Mathf.Cos(phi);
		Vector3 result = default(Vector3);
		result.z = num * num3;
		result.y = y;
		result.x = num * num2;
		return result;
	}

	public Color SampleAtmosphere(Vector3 direction, bool directLight = true)
	{
		Vector3 dir = Components.DomeTransform.InverseTransformDirection(direction);
		Color color = ShaderScatteringColor(dir, directLight);
		color = TOD_HDR2LDR(color);
		return TOD_LINEAR2GAMMA(color);
	}

	public SphericalHarmonicsL2 RenderToSphericalHarmonics()
	{
		SphericalHarmonicsL2 result = default(SphericalHarmonicsL2);
		bool directLight = false;
		Color linear = AmbientColor.linear;
		Vector3 vector = new Vector3(0.612372458f, 0.5f, 0.612372458f);
		Vector3 up = Vector3.up;
		Color linear2 = SampleAtmosphere(up, directLight).linear;
		result.AddDirectionalLight(up, linear2, 0.428571433f);
		Vector3 direction = new Vector3(0f - vector.x, vector.y, 0f - vector.z);
		Color linear3 = SampleAtmosphere(direction, directLight).linear;
		result.AddDirectionalLight(direction, linear3, 0.2857143f);
		Vector3 direction2 = new Vector3(vector.x, vector.y, 0f - vector.z);
		Color linear4 = SampleAtmosphere(direction2, directLight).linear;
		result.AddDirectionalLight(direction2, linear4, 0.2857143f);
		Vector3 direction3 = new Vector3(0f - vector.x, vector.y, vector.z);
		Color linear5 = SampleAtmosphere(direction3, directLight).linear;
		result.AddDirectionalLight(direction3, linear5, 0.2857143f);
		Vector3 direction4 = new Vector3(vector.x, vector.y, vector.z);
		Color linear6 = SampleAtmosphere(direction4, directLight).linear;
		result.AddDirectionalLight(direction4, linear6, 0.2857143f);
		Vector3 left = Vector3.left;
		Color linear7 = SampleAtmosphere(left, directLight).linear;
		result.AddDirectionalLight(left, linear7, 0.142857149f);
		Vector3 right = Vector3.right;
		Color linear8 = SampleAtmosphere(right, directLight).linear;
		result.AddDirectionalLight(right, linear8, 0.142857149f);
		Vector3 back = Vector3.back;
		Color linear9 = SampleAtmosphere(back, directLight).linear;
		result.AddDirectionalLight(back, linear9, 0.142857149f);
		Vector3 forward = Vector3.forward;
		Color linear10 = SampleAtmosphere(forward, directLight).linear;
		result.AddDirectionalLight(forward, linear10, 0.142857149f);
		Vector3 direction5 = new Vector3(0f - vector.x, 0f - vector.y, 0f - vector.z);
		result.AddDirectionalLight(direction5, linear, 0.2857143f);
		Vector3 direction6 = new Vector3(vector.x, 0f - vector.y, 0f - vector.z);
		result.AddDirectionalLight(direction6, linear, 0.2857143f);
		Vector3 direction7 = new Vector3(0f - vector.x, 0f - vector.y, vector.z);
		result.AddDirectionalLight(direction7, linear, 0.2857143f);
		Vector3 direction8 = new Vector3(vector.x, 0f - vector.y, vector.z);
		result.AddDirectionalLight(direction8, linear, 0.2857143f);
		Vector3 down = Vector3.down;
		result.AddDirectionalLight(down, linear, 0.428571433f);
		return result;
	}

	public void RenderToCubemap(RenderTexture targetTexture = null)
	{
		if (!Probe)
		{
			Probe = new GameObject().AddComponent<ReflectionProbe>();
			Probe.name = base.gameObject.name + " Reflection Probe";
			Probe.mode = ReflectionProbeMode.Realtime;
		}
		if (probeRenderID < 0 || Probe.IsFinishedRendering(probeRenderID))
		{
			float num = float.MaxValue;
			Probe.transform.position = Components.DomeTransform.position;
			Probe.size = new Vector3(num, num, num);
			Probe.intensity = RenderSettings.reflectionIntensity;
			Probe.clearFlags = Reflection.ClearFlags;
			Probe.cullingMask = Reflection.CullingMask;
			Probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
			Probe.timeSlicingMode = Reflection.TimeSlicing;
			probeRenderID = Probe.RenderProbe(targetTexture);
		}
	}

	public Color SampleFogColor(bool directLight = true)
	{
		Vector3 vector = Vector3.forward;
		if (Components.Camera != null)
		{
			Vector3 eulerAngles = Components.Camera.transform.rotation.eulerAngles;
			vector = Quaternion.Euler(0f, eulerAngles.y, 0f) * vector;
		}
		Color color = SampleAtmosphere(Vector3.Lerp(vector, Vector3.up, Fog.HeightBias).normalized, directLight);
		return new Color(color.r, color.g, color.b, 1f);
	}

	public Color SampleSkyColor()
	{
		Vector3 sunDirection = SunDirection;
		sunDirection.y = Mathf.Abs(sunDirection.y);
		Color color = SampleAtmosphere(sunDirection.normalized, directLight: false);
		return new Color(color.r, color.g, color.b, 1f);
	}

	public Color SampleEquatorColor()
	{
		Vector3 sunDirection = SunDirection;
		sunDirection.y = 0f;
		Color color = SampleAtmosphere(sunDirection.normalized, directLight: false);
		return new Color(color.r, color.g, color.b, 1f);
	}

	public void UpdateFog()
	{
		switch (Fog.Mode)
		{
		case TOD_FogType.None:
			break;
		case TOD_FogType.Color:
		{
			Color color4 = RenderSettings.fogColor = SampleFogColor(directLight: false);
			break;
		}
		case TOD_FogType.Directional:
		{
			Color color2 = RenderSettings.fogColor = SampleFogColor();
			break;
		}
		}
	}

	public void UpdateAmbient()
	{
		float ambientIntensity = Mathf.Lerp(Night.AmbientMultiplier, Day.AmbientMultiplier, LerpValue);
		switch (Ambient.Mode)
		{
		case TOD_AmbientType.Color:
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight = AmbientColor;
			RenderSettings.ambientIntensity = ambientIntensity;
			break;
		case TOD_AmbientType.Gradient:
		{
			Color ambientColor = AmbientColor;
			Color ambientEquatorColor = SampleEquatorColor();
			Color ambientSkyColor = SampleSkyColor();
			RenderSettings.ambientMode = AmbientMode.Trilight;
			RenderSettings.ambientSkyColor = ambientSkyColor;
			RenderSettings.ambientEquatorColor = ambientEquatorColor;
			RenderSettings.ambientGroundColor = ambientColor;
			RenderSettings.ambientIntensity = ambientIntensity;
			break;
		}
		case TOD_AmbientType.Spherical:
			RenderSettings.ambientMode = AmbientMode.Skybox;
			RenderSettings.ambientLight = AmbientColor;
			RenderSettings.ambientIntensity = ambientIntensity;
			RenderSettings.ambientProbe = RenderToSphericalHarmonics();
			break;
		}
	}

	public void UpdateReflection()
	{
		TOD_ReflectionType mode = Reflection.Mode;
		if (mode == TOD_ReflectionType.Cubemap)
		{
			float reflectionIntensity = Mathf.Lerp(Night.ReflectionMultiplier, Day.ReflectionMultiplier, LerpValue);
			RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
			RenderSettings.reflectionIntensity = reflectionIntensity;
			if (Application.isPlaying)
			{
				RenderToCubemap();
			}
		}
	}

	public void LoadParameters(string xml)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(TOD_Parameters));
		XmlTextReader xmlReader = new XmlTextReader(new StringReader(xml));
		TOD_Parameters tOD_Parameters = xmlSerializer.Deserialize(xmlReader) as TOD_Parameters;
		tOD_Parameters.ToSky(this);
	}

	private void UpdateQualitySettings()
	{
		if (!Headless)
		{
			Mesh mesh = null;
			Mesh mesh2 = null;
			Mesh mesh3 = null;
			Mesh mesh4 = null;
			Mesh mesh5 = null;
			Mesh mesh6 = null;
			switch (MeshQuality)
			{
			case TOD_MeshQualityType.Low:
				mesh = Resources.IcosphereLow;
				mesh2 = Resources.IcosphereLow;
				mesh3 = Resources.IcosphereLow;
				mesh4 = Resources.HalfIcosphereLow;
				mesh5 = Resources.SphereLow;
				break;
			case TOD_MeshQualityType.Medium:
				mesh = Resources.IcosphereMedium;
				mesh2 = Resources.IcosphereMedium;
				mesh3 = Resources.IcosphereLow;
				mesh4 = Resources.HalfIcosphereMedium;
				mesh5 = Resources.SphereMedium;
				break;
			case TOD_MeshQualityType.High:
				mesh = Resources.IcosphereHigh;
				mesh2 = Resources.IcosphereHigh;
				mesh3 = Resources.IcosphereLow;
				mesh4 = Resources.HalfIcosphereHigh;
				mesh5 = Resources.SphereHigh;
				break;
			}
			switch (StarQuality)
			{
			case TOD_StarQualityType.Low:
				mesh6 = Resources.StarsLow;
				break;
			case TOD_StarQualityType.Medium:
				mesh6 = Resources.StarsMedium;
				break;
			case TOD_StarQualityType.High:
				mesh6 = Resources.StarsHigh;
				break;
			}
			if ((bool)Components.SpaceMeshFilter && Components.SpaceMeshFilter.sharedMesh != mesh)
			{
				Components.SpaceMeshFilter.mesh = mesh;
			}
			if ((bool)Components.MoonMeshFilter && Components.MoonMeshFilter.sharedMesh != mesh5)
			{
				Components.MoonMeshFilter.mesh = mesh5;
			}
			if ((bool)Components.AtmosphereMeshFilter && Components.AtmosphereMeshFilter.sharedMesh != mesh2)
			{
				Components.AtmosphereMeshFilter.mesh = mesh2;
			}
			if ((bool)Components.ClearMeshFilter && Components.ClearMeshFilter.sharedMesh != mesh3)
			{
				Components.ClearMeshFilter.mesh = mesh3;
			}
			if ((bool)Components.CloudMeshFilter && Components.CloudMeshFilter.sharedMesh != mesh4)
			{
				Components.CloudMeshFilter.mesh = mesh4;
			}
			if ((bool)Components.StarMeshFilter && Components.StarMeshFilter.sharedMesh != mesh6)
			{
				Components.StarMeshFilter.mesh = mesh6;
			}
		}
	}

	private void UpdateRenderSettings()
	{
		if (!Headless)
		{
			UpdateFog();
			if (!Application.isPlaying || timeSinceAmbientUpdate >= Ambient.UpdateInterval)
			{
				timeSinceAmbientUpdate = 0f;
				UpdateAmbient();
			}
			else
			{
				timeSinceAmbientUpdate += Time.deltaTime;
			}
			if (!Application.isPlaying || timeSinceReflectionUpdate >= Reflection.UpdateInterval)
			{
				timeSinceReflectionUpdate = 0f;
				UpdateReflection();
			}
			else
			{
				timeSinceReflectionUpdate += Time.deltaTime;
			}
		}
	}

	private void UpdateShaderKeywords()
	{
		if (Headless)
		{
			return;
		}
		switch (ColorSpace)
		{
		case TOD_ColorSpaceType.Auto:
			if (QualitySettings.activeColorSpace == UnityEngine.ColorSpace.Linear)
			{
				Shader.EnableKeyword("TOD_OUTPUT_LINEAR");
			}
			else
			{
				Shader.DisableKeyword("TOD_OUTPUT_LINEAR");
			}
			break;
		case TOD_ColorSpaceType.Linear:
			Shader.EnableKeyword("TOD_OUTPUT_LINEAR");
			break;
		case TOD_ColorSpaceType.Gamma:
			Shader.DisableKeyword("TOD_OUTPUT_LINEAR");
			break;
		}
		switch (ColorRange)
		{
		case TOD_ColorRangeType.Auto:
			if ((bool)Components.Camera && Components.Camera.HDR)
			{
				Shader.EnableKeyword("TOD_OUTPUT_HDR");
			}
			else
			{
				Shader.DisableKeyword("TOD_OUTPUT_HDR");
			}
			break;
		case TOD_ColorRangeType.HDR:
			Shader.EnableKeyword("TOD_OUTPUT_HDR");
			break;
		case TOD_ColorRangeType.LDR:
			Shader.DisableKeyword("TOD_OUTPUT_HDR");
			break;
		}
		switch (SkyQuality)
		{
		case TOD_SkyQualityType.PerVertex:
			Shader.DisableKeyword("TOD_SCATTERING_PER_PIXEL");
			break;
		case TOD_SkyQualityType.PerPixel:
			Shader.EnableKeyword("TOD_SCATTERING_PER_PIXEL");
			break;
		}
		switch (CloudQuality)
		{
		case TOD_CloudQualityType.Low:
			Shader.DisableKeyword("TOD_CLOUDS_DENSITY");
			Shader.DisableKeyword("TOD_CLOUDS_BUMPED");
			break;
		case TOD_CloudQualityType.Medium:
			Shader.EnableKeyword("TOD_CLOUDS_DENSITY");
			Shader.DisableKeyword("TOD_CLOUDS_BUMPED");
			break;
		case TOD_CloudQualityType.High:
			Shader.EnableKeyword("TOD_CLOUDS_DENSITY");
			Shader.EnableKeyword("TOD_CLOUDS_BUMPED");
			break;
		}
	}

	private void UpdateShaderProperties()
	{
		if (!Headless)
		{
			Shader.SetGlobalColor(Resources.ID_SunLightColor, SunLightColor);
			Shader.SetGlobalColor(Resources.ID_MoonLightColor, MoonLightColor);
			Shader.SetGlobalColor(Resources.ID_SunSkyColor, SunSkyColor);
			Shader.SetGlobalColor(Resources.ID_MoonSkyColor, MoonSkyColor);
			Shader.SetGlobalColor(Resources.ID_SunMeshColor, SunMeshColor);
			Shader.SetGlobalColor(Resources.ID_MoonMeshColor, MoonMeshColor);
			Shader.SetGlobalColor(Resources.ID_CloudColor, CloudColor);
			Shader.SetGlobalColor(Resources.ID_GroundColor, GroundColor);
			Shader.SetGlobalColor(Resources.ID_AmbientColor, AmbientColor);
			Shader.SetGlobalColor(Resources.ID_MoonHaloColor, MoonHaloColor);
			Shader.SetGlobalVector(Resources.ID_SunDirection, SunDirection);
			Shader.SetGlobalVector(Resources.ID_MoonDirection, MoonDirection);
			Shader.SetGlobalVector(Resources.ID_LightDirection, LightDirection);
			Shader.SetGlobalVector(Resources.ID_LocalSunDirection, LocalSunDirection);
			Shader.SetGlobalVector(Resources.ID_LocalMoonDirection, LocalMoonDirection);
			Shader.SetGlobalVector(Resources.ID_LocalLightDirection, LocalLightDirection);
			Shader.SetGlobalFloat(Resources.ID_Contrast, Atmosphere.Contrast);
			Shader.SetGlobalFloat(Resources.ID_Brightness, SkyBrightness);
			Shader.SetGlobalFloat(Resources.ID_Fogginess, Atmosphere.Fogginess);
			Shader.SetGlobalFloat(Resources.ID_Directionality, Atmosphere.Directionality);
			Shader.SetGlobalFloat(Resources.ID_MoonHaloPower, 1f / Moon.HaloSize);
			float value = Mathf.Lerp(1f, 0f, Clouds.Coverage);
			float num = Mathf.Lerp(1f, 9f, Clouds.Sharpness);
			float value2 = Mathf.Lerp(0f, 1f, Clouds.Attenuation);
			float value3 = Mathf.Lerp(0f, 2f, Clouds.Saturation);
			Shader.SetGlobalFloat(Resources.ID_CloudOpacity, Clouds.Opacity);
			Shader.SetGlobalFloat(Resources.ID_CloudCoverage, value);
			Shader.SetGlobalFloat(Resources.ID_CloudSharpness, 1f / num);
			Shader.SetGlobalFloat(Resources.ID_CloudDensity, num);
			Shader.SetGlobalFloat(Resources.ID_CloudAttenuation, value2);
			Shader.SetGlobalFloat(Resources.ID_CloudSaturation, value3);
			Shader.SetGlobalFloat(Resources.ID_CloudScattering, Clouds.Scattering);
			Shader.SetGlobalFloat(Resources.ID_CloudBrightness, CloudBrightness);
			Shader.SetGlobalVector(Resources.ID_CloudOffset, Components.Animation.OffsetUV);
			Shader.SetGlobalVector(Resources.ID_CloudWind, Components.Animation.CloudUV);
			Shader.SetGlobalVector(Resources.ID_CloudSize, new Vector3(Clouds.Size * 5f, Clouds.Size, Clouds.Size * 5f));
			Shader.SetGlobalFloat(Resources.ID_StarSize, Stars.Size);
			Shader.SetGlobalFloat(Resources.ID_StarBrightness, Stars.Brightness * (1f - Atmosphere.Fogginess) * (1f - LerpValue));
			Shader.SetGlobalFloat(Resources.ID_SunMeshContrast, 1f / Mathf.Max(0.001f, Sun.MeshContrast));
			Shader.SetGlobalFloat(Resources.ID_SunMeshBrightness, Sun.MeshBrightness * (1f - Atmosphere.Fogginess));
			Shader.SetGlobalFloat(Resources.ID_MoonMeshContrast, 1f / Mathf.Max(0.001f, Moon.MeshContrast));
			Shader.SetGlobalFloat(Resources.ID_MoonMeshBrightness, Moon.MeshBrightness * (1f - Atmosphere.Fogginess));
			Shader.SetGlobalVector(Resources.ID_kBetaMie, kBetaMie);
			Shader.SetGlobalVector(Resources.ID_kSun, kSun);
			Shader.SetGlobalVector(Resources.ID_k4PI, k4PI);
			Shader.SetGlobalVector(Resources.ID_kRadius, kRadius);
			Shader.SetGlobalVector(Resources.ID_kScale, kScale);
			Shader.SetGlobalMatrix(Resources.ID_World2Sky, Components.DomeTransform.worldToLocalMatrix);
			Shader.SetGlobalMatrix(Resources.ID_Sky2World, Components.DomeTransform.localToWorldMatrix);
		}
	}

	private float ShaderScale(float inCos)
	{
		float num = 1f - inCos;
		return 0.25f * Mathf.Exp(-0.00287f + num * (0.459f + num * (3.83f + num * (-6.8f + num * 5.25f))));
	}

	private float ShaderMiePhase(float eyeCos, float eyeCos2)
	{
		return kBetaMie.x * (1f + eyeCos2) / Mathf.Pow(kBetaMie.y + kBetaMie.z * eyeCos, 1.5f);
	}

	private float ShaderRayleighPhase(float eyeCos2)
	{
		return 0.75f + 0.75f * eyeCos2;
	}

	private Color ShaderNightSkyColor(Vector3 dir)
	{
		return Color.Lerp(MoonSkyColor, Color.black, dir.y);
	}

	private Color ShaderMoonHaloColor(Vector3 dir)
	{
		return MoonHaloColor * Mathf.Pow(Mathf.Max(0f, Vector3.Dot(dir, LocalMoonDirection)), 1f / Moon.HaloSize);
	}

	private Color TOD_HDR2LDR(Color color)
	{
		return new Color(1f - Mathf.Pow(2f, (0f - Atmosphere.Brightness) * color.r), 1f - Mathf.Pow(2f, (0f - Atmosphere.Brightness) * color.g), 1f - Mathf.Pow(2f, (0f - Atmosphere.Brightness) * color.b), color.a);
	}

	private Color TOD_GAMMA2LINEAR(Color color)
	{
		return new Color(color.r * color.r, color.g * color.g, color.b * color.b, color.a);
	}

	private Color TOD_LINEAR2GAMMA(Color color)
	{
		return new Color(Mathf.Sqrt(color.r), Mathf.Sqrt(color.g), Mathf.Sqrt(color.b), color.a);
	}

	private Color ShaderScatteringColor(Vector3 dir, bool directLight = true)
	{
		dir.y = Mathf.Clamp01(dir.y);
		float x = kRadius.x;
		float y = kRadius.y;
		float w = kRadius.w;
		float x2 = kScale.x;
		float z = kScale.z;
		float w2 = kScale.w;
		float x3 = k4PI.x;
		float y2 = k4PI.y;
		float z2 = k4PI.z;
		float w3 = k4PI.w;
		float x4 = kSun.x;
		float y3 = kSun.y;
		float z3 = kSun.z;
		float w4 = kSun.w;
		Vector3 vector = new Vector3(0f, x + w2, 0f);
		float num = Mathf.Sqrt(w + y * dir.y * dir.y - y) - x * dir.y;
		float num2 = Mathf.Exp(z * (0f - w2));
		float inCos = Vector3.Dot(dir, vector) / (x + w2);
		float num3 = num2 * ShaderScale(inCos);
		float num4 = num / 2f;
		float num5 = num4 * x2;
		Vector3 vector2 = dir * num4;
		Vector3 vector3 = vector + vector2 * 0.5f;
		float num6 = 0f;
		float num7 = 0f;
		float num8 = 0f;
		for (int i = 0; i < 2; i++)
		{
			float magnitude = vector3.magnitude;
			float num9 = 1f / magnitude;
			float num10 = Mathf.Exp(z * (x - magnitude));
			float num11 = num10 * num5;
			float inCos2 = Vector3.Dot(dir, vector3) * num9;
			float inCos3 = Vector3.Dot(LocalSunDirection, vector3) * num9;
			float num12 = num3 + num10 * (ShaderScale(inCos3) - ShaderScale(inCos2));
			float num13 = Mathf.Exp((0f - num12) * (x3 + w3));
			float num14 = Mathf.Exp((0f - num12) * (y2 + w3));
			float num15 = Mathf.Exp((0f - num12) * (z2 + w3));
			num6 += num13 * num11;
			num7 += num14 * num11;
			num8 += num15 * num11;
			vector3 += vector2;
		}
		Color sunSkyColor = SunSkyColor;
		float num16 = sunSkyColor.r * num6 * x4;
		Color sunSkyColor2 = SunSkyColor;
		float num17 = sunSkyColor2.g * num7 * y3;
		Color sunSkyColor3 = SunSkyColor;
		float num18 = sunSkyColor3.b * num8 * z3;
		Color sunSkyColor4 = SunSkyColor;
		float num19 = sunSkyColor4.r * num6 * w4;
		Color sunSkyColor5 = SunSkyColor;
		float num20 = sunSkyColor5.g * num7 * w4;
		Color sunSkyColor6 = SunSkyColor;
		float num21 = sunSkyColor6.b * num8 * w4;
		float num22 = 0f;
		float num23 = 0f;
		float num24 = 0f;
		float t = Mathf.SmoothStep(0f, 1.25f, 0f - dir.y);
		float num25 = Vector3.Dot(LocalSunDirection, dir);
		float eyeCos = num25 * num25;
		float num26 = ShaderRayleighPhase(eyeCos);
		num22 += num26 * num16;
		num23 += num26 * num17;
		num24 += num26 * num18;
		if (directLight)
		{
			float num27 = ShaderMiePhase(num25, eyeCos);
			num22 += num27 * num19;
			num23 += num27 * num20;
			num24 += num27 * num21;
		}
		Color color = ShaderNightSkyColor(dir);
		num22 += color.r;
		num23 += color.g;
		num24 += color.b;
		if (directLight)
		{
			Color color2 = ShaderMoonHaloColor(dir);
			num22 += color2.r;
			num23 += color2.g;
			num24 += color2.b;
		}
		float from = num22;
		Color cloudColor = CloudColor;
		num22 = Mathf.Lerp(from, cloudColor.r, Atmosphere.Fogginess);
		float from2 = num23;
		Color cloudColor2 = CloudColor;
		num23 = Mathf.Lerp(from2, cloudColor2.g, Atmosphere.Fogginess);
		float from3 = num24;
		Color cloudColor3 = CloudColor;
		num24 = Mathf.Lerp(from3, cloudColor3.b, Atmosphere.Fogginess);
		float from4 = num22;
		Color ambientColor = AmbientColor;
		num22 = Mathf.Lerp(from4, ambientColor.r, t);
		float from5 = num23;
		Color ambientColor2 = AmbientColor;
		num23 = Mathf.Lerp(from5, ambientColor2.g, t);
		float from6 = num24;
		Color ambientColor3 = AmbientColor;
		num24 = Mathf.Lerp(from6, ambientColor3.b, t);
		num22 = Mathf.Pow(num22 * Atmosphere.Brightness, Atmosphere.Contrast);
		num23 = Mathf.Pow(num23 * Atmosphere.Brightness, Atmosphere.Contrast);
		num24 = Mathf.Pow(num24 * Atmosphere.Brightness, Atmosphere.Contrast);
		return new Color(num22, num23, num24, 1f);
	}

	private void Initialize()
	{
		Components = GetComponent<TOD_Components>();
		Components.Initialize();
		Resources = GetComponent<TOD_Resources>();
		Resources.Initialize();
		instances.Add(this);
		Initialized = true;
	}

	private void Cleanup()
	{
		if ((bool)Probe)
		{
			UnityEngine.Object.Destroy(Probe.gameObject);
		}
		instances.Remove(this);
		Initialized = false;
	}

	protected void OnEnable()
	{
		LateUpdate();
	}

	protected void OnDisable()
	{
		Cleanup();
	}

	protected void LateUpdate()
	{
		if (!Initialized)
		{
			Initialize();
		}
		UpdateScattering();
		UpdateCelestials();
		UpdateQualitySettings();
		UpdateRenderSettings();
		UpdateShaderKeywords();
		UpdateShaderProperties();
	}

	protected void OnValidate()
	{
		Cycle.DateTime = Cycle.DateTime;
	}

	private void UpdateScattering()
	{
		float num = 0f - Atmosphere.Directionality;
		float num2 = num * num;
		kBetaMie.x = 1.5f * ((1f - num2) / (2f + num2));
		kBetaMie.y = 1f + num2;
		kBetaMie.z = 2f * num;
		float num3 = 0.002f * Atmosphere.MieMultiplier;
		float num4 = 0.002f * Atmosphere.RayleighMultiplier;
		float x = num4 * 40f * 5.27016449f;
		float y = num4 * 40f * 9.473284f;
		float z = num4 * 40f * 19.6438026f;
		float w = num3 * 40f;
		kSun.x = x;
		kSun.y = y;
		kSun.z = z;
		kSun.w = w;
		float x2 = num4 * 4f * (float)Math.PI * 5.27016449f;
		float y2 = num4 * 4f * (float)Math.PI * 9.473284f;
		float z2 = num4 * 4f * (float)Math.PI * 19.6438026f;
		float w2 = num3 * 4f * (float)Math.PI;
		k4PI.x = x2;
		k4PI.y = y2;
		k4PI.z = z2;
		k4PI.w = w2;
		kRadius.x = 1f;
		kRadius.y = 1f;
		kRadius.z = 1.025f;
		kRadius.w = 1.050625f;
		kScale.x = 40.00004f;
		kScale.y = 0.25f;
		kScale.z = 160.000153f;
		kScale.w = 0.0001f;
	}

	private void UpdateCelestials()
	{
		float f = (float)Math.PI / 180f * World.Latitude;
		float num = Mathf.Sin(f);
		float num2 = Mathf.Cos(f);
		float longitude = World.Longitude;
		float num3 = (float)Math.PI / 2f;
		int year = Cycle.Year;
		int month = Cycle.Month;
		int day = Cycle.Day;
		float num4 = Cycle.Hour - World.UTC;
		float num5 = (float)(367 * year - 7 * (year + (month + 9) / 12) / 4 + 275 * month / 9 + day - 730530) + num4 / 24f;
		float num6 = 23.4393f - 3.563E-07f * num5;
		float f2 = (float)Math.PI / 180f * num6;
		float num7 = Mathf.Sin(f2);
		float num8 = Mathf.Cos(f2);
		float num9 = 282.9404f + 4.70935E-05f * num5;
		float num10 = 0.016709f - 1.151E-09f * num5;
		float num11 = 356.047f + 0.985600233f * num5;
		float num12 = (float)Math.PI / 180f * num11;
		float num13 = Mathf.Sin(num12);
		float num14 = Mathf.Cos(num12);
		float f3 = num12 + num10 * num13 * (1f + num10 * num14);
		float num15 = Mathf.Sin(f3);
		float num16 = Mathf.Cos(f3);
		float num17 = num16 - num10;
		float num18 = Mathf.Sqrt(1f - num10 * num10) * num15;
		float num19 = 57.29578f * Mathf.Atan2(num18, num17);
		float num20 = Mathf.Sqrt(num17 * num17 + num18 * num18);
		float num21 = num19 + num9;
		float f4 = (float)Math.PI / 180f * num21;
		float num22 = Mathf.Sin(f4);
		float num23 = Mathf.Cos(f4);
		float num24 = num20 * num23;
		float num25 = num20 * num22;
		float num26 = num24;
		float num27 = num25 * num8;
		float y = num25 * num7;
		float num28 = Mathf.Atan2(num27, num26);
		float f5 = Mathf.Atan2(y, Mathf.Sqrt(num26 * num26 + num27 * num27));
		float num29 = Mathf.Sin(f5);
		float num30 = Mathf.Cos(f5);
		float num31 = num19 + num9;
		float num32 = num31 + 180f;
		float num33 = num32 + 15f * num4;
		float num34 = (float)Math.PI / 180f * (num33 + longitude);
		float f6 = num34 - num28;
		float num35 = Mathf.Sin(f6);
		float num36 = Mathf.Cos(f6);
		float num37 = num36 * num30;
		float num38 = num35 * num30;
		float num39 = num29;
		float num40 = num37 * num - num39 * num2;
		float num41 = num38;
		float y2 = num37 * num2 + num39 * num;
		float num42 = Mathf.Atan2(num41, num40) + (float)Math.PI;
		float num43 = Mathf.Atan2(y2, Mathf.Sqrt(num40 * num40 + num41 * num41));
		float num44 = num3 - num43;
		float num45 = num42;
		float num88;
		float phi;
		if (Moon.Position == TOD_MoonPositionType.Realistic)
		{
			float num46 = 125.1228f - 0.05295381f * num5;
			float num47 = 5.1454f;
			float num48 = 318.0634f + 0.164357319f * num5;
			float num49 = 60.2666f;
			float num50 = 0.0549f;
			float num51 = 115.3654f + 13.0649929f * num5;
			float f7 = (float)Math.PI / 180f * num46;
			float num52 = Mathf.Sin(f7);
			float num53 = Mathf.Cos(f7);
			float f8 = (float)Math.PI / 180f * num47;
			float num54 = Mathf.Sin(f8);
			float num55 = Mathf.Cos(f8);
			float num56 = (float)Math.PI / 180f * num51;
			float num57 = Mathf.Sin(num56);
			float num58 = Mathf.Cos(num56);
			float f9 = num56 + num50 * num57 * (1f + num50 * num58);
			float num59 = Mathf.Sin(f9);
			float num60 = Mathf.Cos(f9);
			float num61 = num49 * (num60 - num50);
			float num62 = num49 * (Mathf.Sqrt(1f - num50 * num50) * num59);
			float num63 = 57.29578f * Mathf.Atan2(num62, num61);
			float num64 = Mathf.Sqrt(num61 * num61 + num62 * num62);
			float num65 = num63 + num48;
			float f10 = (float)Math.PI / 180f * num65;
			float num66 = Mathf.Sin(f10);
			float num67 = Mathf.Cos(f10);
			float num68 = num64 * (num53 * num67 - num52 * num66 * num55);
			float num69 = num64 * (num52 * num67 + num53 * num66 * num55);
			float num70 = num64 * (num66 * num54);
			float num71 = num68;
			float num72 = num69;
			float num73 = num70;
			float num74 = num71;
			float num75 = num72 * num8 - num73 * num7;
			float y3 = num72 * num7 + num73 * num8;
			float num76 = Mathf.Atan2(num75, num74);
			float f11 = Mathf.Atan2(y3, Mathf.Sqrt(num74 * num74 + num75 * num75));
			float num77 = Mathf.Sin(f11);
			float num78 = Mathf.Cos(f11);
			float f12 = num34 - num76;
			float num79 = Mathf.Sin(f12);
			float num80 = Mathf.Cos(f12);
			float num81 = num80 * num78;
			float num82 = num79 * num78;
			float num83 = num77;
			float num84 = num81 * num - num83 * num2;
			float num85 = num82;
			float y4 = num81 * num2 + num83 * num;
			float num86 = Mathf.Atan2(num85, num84) + (float)Math.PI;
			float num87 = Mathf.Atan2(y4, Mathf.Sqrt(num84 * num84 + num85 * num85));
			num88 = num3 - num87;
			phi = num86;
		}
		else
		{
			num88 = num44 - (float)Math.PI;
			phi = num45;
		}
		SunZenith = 57.29578f * num44;
		MoonZenith = 57.29578f * num88;
		Quaternion quaternion = Quaternion.Euler(90f - World.Latitude, 0f, 0f) * Quaternion.Euler(0f, World.Longitude, 0f) * Quaternion.Euler(0f, num34 * 57.29578f, 0f);
		if (Stars.Position == TOD_StarsPositionType.Rotating)
		{
			Components.SpaceTransform.localRotation = quaternion;
			Components.StarTransform.localRotation = quaternion;
		}
		else
		{
			Components.SpaceTransform.localRotation = Quaternion.identity;
			Components.StarTransform.localRotation = Quaternion.identity;
		}
		Vector3 localPosition = OrbitalToLocal(num44, num45);
		Components.SunTransform.localPosition = localPosition;
		Components.SunTransform.LookAt(Components.DomeTransform.position, Components.SunTransform.up);
		Vector3 localPosition2 = OrbitalToLocal(num88, phi);
		Vector3 worldUp = quaternion * -Vector3.right;
		Components.MoonTransform.localPosition = localPosition2;
		Components.MoonTransform.LookAt(Components.DomeTransform.position, worldUp);
		float num89 = 2f * Mathf.Tan((float)Math.PI / 120f * Sun.MeshSize);
		Vector3 localScale = new Vector3(num89, num89, num89);
		Components.SunTransform.localScale = localScale;
		float num90 = 2f * Mathf.Tan((float)Math.PI / 180f * Moon.MeshSize);
		Vector3 localScale2 = new Vector3(num90, num90, num90);
		Components.MoonTransform.localScale = localScale2;
		bool enabled = true;
		Components.SpaceRenderer.enabled = enabled;
		Vector3 localPosition3 = Components.SunTransform.localPosition;
		bool enabled2 = localPosition3.y > 0f - num89;
		Components.SunRenderer.enabled = enabled2;
		Vector3 localPosition4 = Components.MoonTransform.localPosition;
		bool enabled3 = localPosition4.y > 0f - num90;
		Components.MoonRenderer.enabled = enabled3;
		bool enabled4 = true;
		Components.AtmosphereRenderer.enabled = enabled4;
		bool enabled5 = Components.Rays != null;
		Components.ClearRenderer.enabled = enabled5;
		bool enabled6 = Clouds.Coverage > 0f && Clouds.Opacity > 0f;
		Components.CloudRenderer.enabled = enabled6;
		LerpValue = Mathf.InverseLerp(105f, 80f, SunZenith);
		float time = 1f - LerpValue;
		float num91 = 1f - Atmosphere.Fogginess;
		float num92 = Mathf.Clamp01((LerpValue - 0.1f) / 0.9f);
		float num93 = Mathf.Clamp01((0.1f - LerpValue) / 0.1f) * Mathf.Clamp01((90f - num88 * 57.29578f) / 5f);
		SunLightColor = Day.LightColor.Evaluate(time);
		MoonLightColor = Night.LightColor.Evaluate(time);
		SunRayColor = TOD_Util.MulRGB(Day.RayColor.Evaluate(time), num91 * num92 * Day.ColorMultiplier);
		MoonRayColor = TOD_Util.MulRGB(Night.RayColor.Evaluate(time), num91 * num93 * Night.ColorMultiplier);
		SunSkyColor = Day.SkyColor.Evaluate(time);
		MoonSkyColor = Night.SkyColor.Evaluate(time);
		SunMeshColor = Sun.MeshColor.Evaluate(time);
		MoonMeshColor = Moon.MeshColor.Evaluate(time);
		Color b = Day.CloudColor.Evaluate(time);
		Color a = Night.CloudColor.Evaluate(time);
		CloudColor = Color.Lerp(a, b, LerpValue);
		Color color = Day.AmbientColor.Evaluate(time);
		Color color2 = Night.AmbientColor.Evaluate(time);
		AmbientColor = Color.Lerp(color2, color, LerpValue);
		Color b2 = color;
		Color a2 = color2;
		GroundColor = Color.Lerp(a2, b2, LerpValue);
		MoonHaloColor = TOD_Util.MulRGB(Moon.HaloColor.Evaluate(time), num93);
		SkyBrightness = Mathf.Lerp(0.75f * Atmosphere.Brightness * Night.ColorMultiplier, Atmosphere.Brightness * Day.ColorMultiplier, LerpValue);
		CloudBrightness = Mathf.Lerp(0.25f * Clouds.Brightness * Night.ColorMultiplier * Night.ColorMultiplier, Clouds.Brightness * Day.ColorMultiplier * Day.ColorMultiplier, LerpValue);
		float shadowStrength;
		float intensity;
		Color color3;
		if (LerpValue > 0.1f)
		{
			IsDay = true;
			IsNight = false;
			shadowStrength = Day.ShadowStrength;
			intensity = Mathf.Lerp(0f, Day.LightIntensity, num91 * num92);
			color3 = SunLightColor;
			RayColor = SunRayColor;
		}
		else
		{
			IsDay = false;
			IsNight = true;
			shadowStrength = Night.ShadowStrength;
			intensity = Mathf.Lerp(0f, Night.LightIntensity, num91 * num93);
			color3 = MoonLightColor;
			RayColor = MoonRayColor;
		}
		Components.LightSource.color = color3;
		Components.LightSource.intensity = intensity;
		Components.LightSource.shadowStrength = shadowStrength;
		if (!Application.isPlaying || timeSinceLightUpdate >= Light.UpdateInterval)
		{
			timeSinceLightUpdate = 0f;
			Vector3 localPosition5 = (!IsNight) ? OrbitalToLocal(Mathf.Min(num44, (1f - Light.MinimumHeight) * (float)Math.PI / 2f), num45) : OrbitalToLocal(Mathf.Min(num88, (1f - Light.MinimumHeight) * (float)Math.PI / 2f), phi);
			Components.LightTransform.localPosition = localPosition5;
			Components.LightTransform.LookAt(Components.DomeTransform.position);
		}
		else
		{
			timeSinceLightUpdate += Time.deltaTime;
		}
		SunDirection = -Components.SunTransform.forward;
		LocalSunDirection = Components.DomeTransform.InverseTransformDirection(SunDirection);
		MoonDirection = -Components.MoonTransform.forward;
		LocalMoonDirection = Components.DomeTransform.InverseTransformDirection(MoonDirection);
		LightDirection = -Components.LightTransform.forward;
		LocalLightDirection = Components.DomeTransform.InverseTransformDirection(LightDirection);
	}
}
