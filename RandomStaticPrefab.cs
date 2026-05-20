// DecompilerFi decompiler from Assembly-CSharp.dll class: RandomStaticPrefab
using UnityEngine;

public class RandomStaticPrefab : MonoBehaviour
{
	public float Probability = 0.5f;

	public string ResourceFolder = string.Empty;

	protected void Start()
	{
		Vector3 position = base.transform.position;
		uint seed = position.Seed();
		if (SeedRandom.Value(ref seed) > Probability)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		Prefab prefab = Prefab.LoadRandom("autospawn/" + ResourceFolder, ref seed, GameManager.client);
		prefab.Spawn(base.transform);
		UnityEngine.Object.Destroy(this);
	}
}
