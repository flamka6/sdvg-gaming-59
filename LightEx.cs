// DecompilerFi decompiler from Assembly-CSharp.dll class: LightEx
using UnityEngine;

[ExecuteInEditMode]
public class LightEx : MonoBehaviour
{
	public Light lightComponent;

	public bool alterColor;

	public float colorTimeScale = 1f;

	public Color colorA = Color.red;

	public Color colorB = Color.yellow;

	public AnimationCurve blendCurve = new AnimationCurve();

	public bool alterIntensity;

	public float intensityTimeScale = 1f;

	public AnimationCurve intenseCurve = new AnimationCurve();

	public bool loopIntensity = true;

	internal float enableTime;

	private void OnEnable()
	{
		enableTime = Time.time;
	}

	private void Update()
	{
		if (lightComponent == null)
		{
			return;
		}
		float num = Time.time - enableTime;
		if (!Application.isPlaying)
		{
			num = Time.realtimeSinceStartup;
		}
		if (alterColor)
		{
			float t = blendCurve.Evaluate(num * colorTimeScale % 1f);
			Color color = Color.Lerp(colorA, colorB, t);
			color.a = 1f;
			lightComponent.color = color;
		}
		if (alterIntensity)
		{
			float num2 = num * intensityTimeScale;
			if (loopIntensity)
			{
				num2 %= 1f;
			}
			lightComponent.intensity = intenseCurve.Evaluate(num2);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Update();
	}
}
