// DecompilerFi decompiler from Assembly-CSharp.dll class: RandomDestroy
using UnityEngine;

public class RandomDestroy : MonoBehaviour
{
	public float Probability = 0.5f;

	protected void Start()
	{
		uint seed = base.transform.position.Seed();
		if (SeedRandom.Value(ref seed) > Probability)
		{
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
