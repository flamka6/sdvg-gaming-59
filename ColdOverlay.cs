// DecompilerFi decompiler from Assembly-CSharp.dll class: ColdOverlay
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class ColdOverlay : MonoBehaviour
{
	internal bool isPlaying;

	public ScreenOverlay screenOverlay;

	public CC_Frost frost;

	public LensDirtiness lensDirtyness;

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
		if ((bool)screenOverlay)
		{
			screenOverlay.intensity = intensity * 0.25f;
		}
		if ((bool)frost)
		{
			frost.darkness = intensity * 60f;
		}
		if ((bool)lensDirtyness)
		{
			lensDirtyness.gain = intensity * 0.5f;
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
		float target = Mathf.InverseLerp(0f, -20f, localPlayer.metabolism.temperature.value);
		smoothCurrent = Mathf.SmoothDamp(smoothCurrent, target, ref smoothVelocity, Time.smoothDeltaTime);
		return smoothCurrent;
	}
}
