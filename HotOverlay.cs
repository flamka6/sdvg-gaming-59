// DecompilerFi decompiler from Assembly-CSharp.dll class: HotOverlay
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class HotOverlay : MonoBehaviour
{
	internal bool isPlaying;

	public LensDirtiness lensDirtyness;

	public VignetteAndChromaticAberration vingette;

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
		if ((bool)lensDirtyness)
		{
			lensDirtyness.gain = intensity * 1f;
		}
		if ((bool)vingette)
		{
			vingette.blur = 2f * intensity;
			vingette.blurDistance = 0.5f + 1f * intensity;
		}
	}

	private float GetIntensity()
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
		if (localPlayer.IsSpectating())
		{
			return 0f;
		}
		float target = Mathf.InverseLerp(30f, 50f, localPlayer.metabolism.temperature.value);
		smoothCurrent = Mathf.SmoothDamp(smoothCurrent, target, ref smoothVelocity, Time.smoothDeltaTime);
		return smoothCurrent;
	}
}
