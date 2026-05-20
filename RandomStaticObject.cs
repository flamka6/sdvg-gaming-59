// DecompilerFi decompiler from Assembly-CSharp.dll class: RandomStaticObject
using UnityEngine;

public class RandomStaticObject : MonoBehaviour
{
	public float Probability = 0.5f;

	public GameObject[] Candidates;

	private GameObject instance;

	protected void Start()
	{
		Vector3 position = base.transform.position;
		uint seed = position.Seed();
		if (SeedRandom.Value(ref seed) > Probability)
		{
			for (int i = 0; i < Candidates.Length; i++)
			{
				UnityEngine.Object.Destroy(Candidates[i]);
			}
			UnityEngine.Object.Destroy(this);
			return;
		}
		int num = SeedRandom.Range(seed, 0, base.transform.childCount);
		for (int j = 0; j < Candidates.Length; j++)
		{
			GameObject gameObject = Candidates[j];
			if (j == num)
			{
				gameObject.SetActive(value: true);
			}
			else
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		UnityEngine.Object.Destroy(this);
	}
}
