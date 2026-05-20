// DecompilerFi decompiler from Assembly-CSharp.dll class: RadiationOverlay
using UnityEngine;
using UnityStandardAssets.ImageEffects;

[RequireComponent(typeof(Camera))]
[RequireComponent(typeof(NoiseAndGrain))]
[RequireComponent(typeof(ColorCorrectionCurves))]
public class RadiationOverlay : MonoBehaviour
{
	public SoundDefinition[] geigerSounds;

	private Sound sound;

	private Camera cam;

	private ColorCorrectionCurves colourCorrection;

	private NoiseAndGrain noiseAndGrain;

	private float smoothRadiationCurrent;

	private float smoothRadiationVelocity;

	private float smoothRadiationExposureCurrent;

	private float smoothRadiationExposureVelocity;

	protected void Start()
	{
		cam = GetComponent<Camera>();
		cam.enabled = false;
		colourCorrection = GetComponent<ColorCorrectionCurves>();
		noiseAndGrain = GetComponent<NoiseAndGrain>();
	}

	protected void Update()
	{
		float radationExposureFraction = GetRadationExposureFraction();
		float radationFraction = GetRadationFraction();
		if (radationFraction > 0f)
		{
			if (!cam.enabled)
			{
				cam.enabled = true;
			}
			colourCorrection.saturation = 1f - radationFraction * 0.8f;
			noiseAndGrain.generalIntensity = radationFraction;
			noiseAndGrain.intensityMultiplier = radationFraction * 2f;
		}
		else if (cam.enabled)
		{
			cam.enabled = false;
		}
		if (radationExposureFraction > 0f)
		{
			UpdateSound(radationExposureFraction);
		}
		else if ((bool)sound)
		{
			sound.FadeOutAndRecycle(0.5f);
		}
	}

	private void UpdateSound(float exposure)
	{
		int num = (int)(exposure * (float)geigerSounds.Length);
		if (num >= geigerSounds.Length)
		{
			return;
		}
		SoundDefinition soundDefinition = geigerSounds[num];
		if (!sound || soundDefinition != sound.definition)
		{
			if ((bool)sound)
			{
				sound.FadeOutAndRecycle(0.5f);
			}
			sound = SoundManager.CreateSound(soundDefinition, base.gameObject, firstPerson: true);
			sound.FadeIn(0.5f);
			sound.Play();
		}
	}

	private float GetRadationFraction()
	{
		BasePlayer localPlayer = BasePlayer.LocalPlayer;
		if (localPlayer == null)
		{
			return 0f;
		}
		if (localPlayer.IsDead())
		{
			return 0f;
		}
		smoothRadiationCurrent = Mathf.SmoothDamp(smoothRadiationCurrent, Mathf.Clamp01(localPlayer.metabolism.radiation_poison.value / 100f), ref smoothRadiationVelocity, Time.smoothDeltaTime);
		return smoothRadiationCurrent;
	}

	private float GetRadationExposureFraction()
	{
		BasePlayer localPlayer = BasePlayer.LocalPlayer;
		if (localPlayer == null)
		{
			return 0f;
		}
		if (localPlayer.IsDead())
		{
			return 0f;
		}
		smoothRadiationExposureCurrent = Mathf.SmoothDamp(smoothRadiationExposureCurrent, localPlayer.metabolism.radiation_level.Fraction(), ref smoothRadiationExposureVelocity, Time.smoothDeltaTime);
		return smoothRadiationExposureCurrent;
	}
}
