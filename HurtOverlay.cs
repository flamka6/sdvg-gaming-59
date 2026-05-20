// DecompilerFi decompiler from Assembly-CSharp.dll class: HurtOverlay
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class HurtOverlay : MonoBehaviour
{
	internal bool isPlaying;

	public ScreenOverlay bloodOverlay;

	public VignetteAndChromaticAberration vignetting;

	public NoiseAndGrain noiseAndGrain;

	public CC_Grayscale grayScale;

	private Camera cam;

	private float smoothCurrent;

	private float smoothVelocity;

	protected void Start()
	{
		cam = GetComponent<Camera>();
		cam.enabled = false;
	}

	protected void Update()
	{
		float intensity = GetIntensity();
		if (intensity <= 0f)
		{
			cam.enabled = false;
			return;
		}
		cam.enabled = true;
		if ((bool)bloodOverlay)
		{
			bloodOverlay.intensity = intensity * 3f;
		}
		if ((bool)vignetting)
		{
			vignetting.intensity = intensity * 1f;
			vignetting.chromaticAberration = intensity * 5f;
			vignetting.blurDistance = intensity;
			vignetting.blurSpread = intensity * 1f;
		}
		if ((bool)noiseAndGrain)
		{
			noiseAndGrain.intensityMultiplier = intensity * 0.5f;
		}
		if ((bool)grayScale)
		{
			grayScale.amount = intensity * 0.75f;
		}
	}

	private float GetIntensity()
	{
		BasePlayer localPlayer = BasePlayer.LocalPlayer;
		if (localPlayer == null)
		{
			return 0f;
		}
		if (localPlayer.IsSpectating())
		{
			return 0f;
		}
		if (localPlayer.IsDead())
		{
			return 1f;
		}
		if (localPlayer.IsWounded())
		{
			return 1f;
		}
		float num = localPlayer.metabolism.bleeding.Fraction();
		float num2 = Mathf.InverseLerp(50f, 5f, localPlayer.health);
		float target = Mathf.Clamp01(num2 + num);
		smoothCurrent = Mathf.SmoothDamp(smoothCurrent, target, ref smoothVelocity, Time.smoothDeltaTime);
		return smoothCurrent;
	}
}
