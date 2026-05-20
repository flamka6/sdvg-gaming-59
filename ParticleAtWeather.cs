// DecompilerFi decompiler from Assembly-CSharp.dll class: ParticleAtWeather
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleAtWeather : MonoBehaviour
{
	public TOD_WeatherType type;

	public float fadeTime = 1f;

	private float lerpTime;

	private ParticleSystem particleComponent;

	private float particleEmission;

	protected void Start()
	{
		particleComponent = GetComponent<ParticleSystem>();
		particleEmission = particleComponent.emissionRate;
		particleComponent.emissionRate = ((TOD_Sky.Instance.Components.Weather.Weather != type) ? 0f : particleEmission);
	}

	protected void Update()
	{
		int num = (TOD_Sky.Instance.Components.Weather.Weather == type) ? 1 : (-1);
		lerpTime = Mathf.Clamp01(lerpTime + (float)num * Time.deltaTime / fadeTime);
		particleComponent.emissionRate = Mathf.Lerp(0f, particleEmission, lerpTime);
	}
}
