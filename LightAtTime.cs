// DecompilerFi decompiler from Assembly-CSharp.dll class: LightAtTime
using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightAtTime : MonoBehaviour
{
	public AnimationCurve Intensity = new AnimationCurve
	{
		keys = new Keyframe[3]
		{
			new Keyframe(0f, 0f),
			new Keyframe(12f, 1f),
			new Keyframe(24f, 0f)
		}
	};

	private Light lightComponent;

	protected void Start()
	{
		lightComponent = GetComponent<Light>();
	}

	protected void Update()
	{
		lightComponent.intensity = Intensity.Evaluate(TOD_Sky.Instance.Cycle.Hour);
		lightComponent.enabled = (lightComponent.intensity > 0f);
	}
}
