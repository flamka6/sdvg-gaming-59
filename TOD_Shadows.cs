// DecompilerFi decompiler from Assembly-CSharp.dll class: TOD_Shadows
using UnityEngine;

[AddComponentMenu("Time of Day/Camera Cloud Shadows")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class TOD_Shadows : TOD_ImageEffect
{
	public Shader ShadowShader;

	public Texture2D CloudTexture;

	[Range(0f, 1f)]
	public float Cutoff;

	[Range(0f, 1f)]
	public float Fade;

	[Range(0f, 1f)]
	public float Intensity = 0.5f;

	private Material shadowMaterial;

	protected void OnEnable()
	{
		if (!ShadowShader)
		{
			ShadowShader = Shader.Find("Hidden/Time of Day/Cloud Shadows");
		}
		shadowMaterial = CreateMaterial(ShadowShader);
	}

	protected void OnDisable()
	{
		if ((bool)shadowMaterial)
		{
			UnityEngine.Object.DestroyImmediate(shadowMaterial);
		}
	}

	[ImageEffectOpaque]
	protected void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!CheckSupport(needDepth: true))
		{
			Graphics.Blit(source, destination);
			return;
		}
		sky.Components.Shadows = this;
		shadowMaterial.SetMatrix("_FrustumCornersWS", FrustumCorners());
		shadowMaterial.SetTexture("_CloudTex", CloudTexture);
		shadowMaterial.SetFloat("_Cutoff", Cutoff);
		shadowMaterial.SetFloat("_Fade", Fade);
		shadowMaterial.SetFloat("_Intensity", Intensity * Mathf.Clamp01(1f - sky.SunZenith / 90f));
		CustomBlit(source, destination, shadowMaterial);
	}
}
