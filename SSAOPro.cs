// DecompilerFi decompiler from Assembly-CSharp.dll class: SSAOPro
using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/SSAO Pro")]
public class SSAOPro : MonoBehaviour
{
	public enum BlurMode
	{
		None,
		Gaussian,
		Bilateral
	}

	public enum SampleCount
	{
		VeryLow,
		Low,
		Medium,
		High
	}

	public enum AOMode
	{
		V11,
		V12
	}

	public AOMode Mode = AOMode.V12;

	public Texture2D NoiseTexture;

	public bool HighPrecision;

	public SampleCount Samples = SampleCount.Medium;

	[Range(1f, 4f)]
	public int Downsampling = 1;

	[Range(0.01f, 1.25f)]
	public float Radius = 0.125f;

	[Range(0f, 16f)]
	public float Intensity = 2f;

	[Range(0f, 30f)]
	public float Distance = 1f;

	[Range(0f, 1f)]
	public float Bias = 0.1f;

	[Range(0f, 1f)]
	public float LumContribution = 0.6f;

	public Color OcclusionColor = Color.black;

	public float CutoffDistance = 150f;

	public float CutoffFalloff = 50f;

	public BlurMode Blur;

	public bool BlurDownsampling;

	public bool DebugAO;

	protected Shader m_ShaderSSAO_v1;

	protected Shader m_ShaderSSAO_v2;

	protected Shader m_ShaderDepthNormal;

	protected Material m_Material_v1;

	protected Material m_Material_v2;

	protected Camera m_Camera;

	protected Camera m_RWSCamera;

	protected RenderTextureFormat m_RTFormat = RenderTextureFormat.RFloat;

	private bool __useNoise;

	private bool __highPrecision;

	private float __lumContribution;

	private Color __occlusionColor = Color.black;

	private SampleCount __samples = SampleCount.Medium;

	private AOMode __aoMode = AOMode.V12;

	public Material Material
	{
		get
		{
			if (Mode == AOMode.V11)
			{
				if (m_Material_v1 == null)
				{
					m_Material_v1 = new Material(ShaderSSAO);
					m_Material_v1.hideFlags = HideFlags.HideAndDontSave;
				}
				return m_Material_v1;
			}
			if (m_Material_v2 == null)
			{
				m_Material_v2 = new Material(ShaderSSAO);
				m_Material_v2.hideFlags = HideFlags.HideAndDontSave;
			}
			return m_Material_v2;
		}
	}

	public Shader ShaderSSAO
	{
		get
		{
			if (Mode == AOMode.V11)
			{
				if (m_ShaderSSAO_v1 == null)
				{
					m_ShaderSSAO_v1 = Shader.Find("Hidden/SSAO Pro V1");
				}
				return m_ShaderSSAO_v1;
			}
			if (m_ShaderSSAO_v2 == null)
			{
				m_ShaderSSAO_v2 = Shader.Find("Hidden/SSAO Pro V2");
			}
			return m_ShaderSSAO_v2;
		}
	}

	public Shader ShaderDepthNormal
	{
		get
		{
			if (m_ShaderDepthNormal == null)
			{
				m_ShaderDepthNormal = Shader.Find("Hidden/SSAO Pro - Depth Normal Map");
			}
			return m_ShaderDepthNormal;
		}
	}

	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			UnityEngine.Debug.LogWarning("Image Effects are not supported on this platform.");
			base.enabled = false;
		}
		else if (SystemInfo.supportsRenderTextures)
		{
			if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RFloat))
			{
				if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
				{
					UnityEngine.Debug.LogWarning("RFloat && Depth RenderTextures are not supported on this platform.");
					base.enabled = false;
					return;
				}
				m_RTFormat = RenderTextureFormat.Depth;
			}
			if (ShaderSSAO != null && !ShaderSSAO.isSupported)
			{
				UnityEngine.Debug.LogWarning("Unsupported shader (SSAO).");
				base.enabled = false;
			}
			else if (ShaderDepthNormal != null && !ShaderDepthNormal.isSupported)
			{
				UnityEngine.Debug.LogWarning("Unsupported shader (DepthNormal).");
				base.enabled = false;
			}
			else
			{
				CheckShaderStates(force: true);
			}
		}
		else
		{
			UnityEngine.Debug.LogWarning("RenderTextures are not supported on this platform.");
			base.enabled = false;
		}
	}

	private void OnEnable()
	{
		m_Camera = GetComponent<Camera>();
		m_Camera.depthTextureMode |= DepthTextureMode.DepthNormals;
	}

	private void OnDestroy()
	{
		if (m_Material_v1 != null)
		{
			UnityEngine.Object.DestroyImmediate(m_Material_v1);
		}
		if (m_Material_v2 != null)
		{
			UnityEngine.Object.DestroyImmediate(m_Material_v2);
		}
		if (m_RWSCamera != null)
		{
			UnityEngine.Object.DestroyImmediate(m_RWSCamera.gameObject);
		}
	}

	private void OnPreRender()
	{
		if (HighPrecision)
		{
			if (m_RWSCamera == null)
			{
				GameObject gameObject = new GameObject("Depth Normal Camera", typeof(Camera));
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				m_RWSCamera = gameObject.GetComponent<Camera>();
				m_RWSCamera.CopyFrom(m_Camera);
				m_RWSCamera.renderingPath = RenderingPath.Forward;
				m_RWSCamera.clearFlags = CameraClearFlags.Color;
				m_RWSCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
				m_RWSCamera.enabled = false;
			}
			m_RWSCamera.CopyFrom(m_Camera);
			m_RWSCamera.rect = new Rect(0f, 0f, 1f, 1f);
			m_RWSCamera.renderingPath = RenderingPath.Forward;
			m_RWSCamera.clearFlags = CameraClearFlags.Color;
			m_RWSCamera.backgroundColor = new Color(1f, 1f, 1f, 1f);
			m_RWSCamera.farClipPlane = CutoffDistance;
			RenderTexture temporary = RenderTexture.GetTemporary(m_Camera.pixelWidth, m_Camera.pixelHeight, 24, m_RTFormat);
			temporary.filterMode = FilterMode.Bilinear;
			m_RWSCamera.targetTexture = temporary;
			m_RWSCamera.RenderWithShader(m_ShaderDepthNormal, "RenderType");
			temporary.SetGlobalShaderProperty("_DepthNormalMapF32");
			m_RWSCamera.targetTexture = null;
			RenderTexture.ReleaseTemporary(temporary);
		}
	}

	[ImageEffectOpaque]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (ShaderSSAO == null || ShaderDepthNormal == null)
		{
			Graphics.Blit(source, destination);
			return;
		}
		CheckShaderStates(force: false);
		if (NoiseTexture != null)
		{
			Material.SetTexture("_NoiseTex", NoiseTexture);
		}
		if (Mode == AOMode.V11)
		{
			Material.SetMatrix("_InverseViewProject", m_Camera.projectionMatrix.inverse);
		}
		else
		{
			Material.SetMatrix("_InverseViewProject", (m_Camera.projectionMatrix * m_Camera.worldToCameraMatrix).inverse);
			Material.SetMatrix("_CameraModelView", m_Camera.cameraToWorldMatrix);
		}
		Material.SetVector("_Params1", new Vector4((!(NoiseTexture == null)) ? ((float)NoiseTexture.width) : 0f, Radius, Intensity, Distance));
		Material.SetVector("_Params2", new Vector4(Bias, LumContribution, CutoffDistance, CutoffFalloff));
		Material.SetColor("_OcclusionColor", OcclusionColor);
		if (Blur == BlurMode.None)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(source.width / Downsampling, source.height / Downsampling, 0);
			Graphics.Blit(temporary, temporary, Material, 0);
			if (DebugAO)
			{
				Graphics.Blit(source, temporary, Material, 1);
				Graphics.Blit(temporary, destination);
				RenderTexture.ReleaseTemporary(temporary);
			}
			else
			{
				Graphics.Blit(source, temporary, Material, 1);
				Material.SetTexture("_SSAOTex", temporary);
				Graphics.Blit(source, destination, Material, 4);
				RenderTexture.ReleaseTemporary(temporary);
			}
			return;
		}
		int pass = (Blur != BlurMode.Bilateral) ? 2 : 3;
		int num = (!BlurDownsampling) ? 1 : Downsampling;
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / num, source.height / num, 0);
		RenderTexture temporary3 = RenderTexture.GetTemporary(source.width / Downsampling, source.height / Downsampling, 0);
		Graphics.Blit(temporary2, temporary2, Material, 0);
		Graphics.Blit(source, temporary2, Material, 1);
		Material.SetVector("_Direction", new Vector2(1f / (float)source.width, 0f));
		Graphics.Blit(temporary2, temporary3, Material, pass);
		Material.SetVector("_Direction", new Vector2(0f, 1f / (float)source.height));
		if (!DebugAO)
		{
			Graphics.Blit(temporary3, temporary2, Material, pass);
			Material.SetTexture("_SSAOTex", temporary2);
			Graphics.Blit(source, destination, Material, 4);
		}
		else
		{
			Graphics.Blit(temporary3, destination, Material, pass);
		}
		RenderTexture.ReleaseTemporary(temporary2);
		RenderTexture.ReleaseTemporary(temporary3);
	}

	private void CheckShaderStates(bool force)
	{
		if (!HighPrecision)
		{
			m_Camera.depthTextureMode |= DepthTextureMode.Depth;
		}
		if (force || __aoMode != Mode || __useNoise != (NoiseTexture != null) || __highPrecision != HighPrecision || __lumContribution != LumContribution || !(__occlusionColor == OcclusionColor) || __samples != Samples)
		{
			Material.shaderKeywords = new string[5]
			{
				(!(NoiseTexture != null)) ? "NOISE_OFF" : "NOISE_ON",
				(!HighPrecision) ? "HIGH_PRECISION_OFF" : "HIGH_PRECISION_ON",
				(!(LumContribution > 0.0001f)) ? "LUM_CONTRIB_OFF" : "LUM_CONTRIB_ON",
				(!(OcclusionColor == Color.black)) ? "CUSTOM_COLOR_ON" : "CUSTOM_COLOR_OFF",
				(Samples == SampleCount.Low) ? "SAMPLES_LOW" : ((Samples == SampleCount.Medium) ? "SAMPLES_MEDIUM" : ((Samples != SampleCount.High) ? "SAMPLES_VERY_LOW" : "SAMPLES_HIGH"))
			};
			__useNoise = (NoiseTexture != null);
			__highPrecision = HighPrecision;
			__lumContribution = LumContribution;
			__occlusionColor = OcclusionColor;
			__samples = Samples;
			__aoMode = Mode;
		}
	}
}
