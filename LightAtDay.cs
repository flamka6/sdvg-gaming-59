// DecompilerFi decompiler from Assembly-CSharp.dll class: LightAtDay
using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightAtDay : MonoBehaviour
{
	public float fadeTime = 1f;

	private float lerpTime;

	private Light lightComponent;

	private float lightIntensity;

	protected void Start()
	{
		lightComponent = GetComponent<Light>();
		lightIntensity = lightComponent.intensity;
		lightComponent.enabled = TOD_Sky.Instance.IsDay;
	}

	protected void Update()
	{
		int num = TOD_Sky.Instance.IsDay ? 1 : (-1);
		lerpTime = Mathf.Clamp01(lerpTime + (float)num * Time.deltaTime / fadeTime);
		lightComponent.intensity = Mathf.Lerp(0f, lightIntensity, lerpTime);
		lightComponent.enabled = (lightComponent.intensity > 0f);
	}
}
