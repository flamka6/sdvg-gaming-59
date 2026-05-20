// DecompilerFi decompiler from Assembly-CSharp.dll class: ParticleAtNight
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleAtNight : MonoBehaviour
{
	public float fadeTime = 1f;

	private float lerpTime;

	private ParticleSystem particleComponent;

	private float particleEmission;

	protected void Start()
	{
		particleComponent = GetComponent<ParticleSystem>();
		particleEmission = particleComponent.emissionRate;
		particleComponent.emissionRate = ((!TOD_Sky.Instance.IsNight) ? 0f : particleEmission);
	}

	protected void Update()
	{
		int num = TOD_Sky.Instance.IsNight ? 1 : (-1);
		lerpTime = Mathf.Clamp01(lerpTime + (float)num * Time.deltaTime / fadeTime);
		particleComponent.emissionRate = Mathf.Lerp(0f, particleEmission, lerpTime);
	}
}
