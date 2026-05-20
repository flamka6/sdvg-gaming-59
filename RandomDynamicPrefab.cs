// DecompilerFi decompiler from Assembly-CSharp.dll class: RandomDynamicPrefab
using UnityEngine;

public class RandomDynamicPrefab : MonoBehaviour, ICullable
{
	public float Probability = 0.5f;

	public string ResourceFolder = string.Empty;

	private Prefab prefab;

	private GameObject instance;

	protected void OnEnable()
	{
		uint seed = base.transform.position.Seed();
		if (SeedRandom.Value(ref seed) > Probability || SingletonComponent<CullGrid>.Instance == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		prefab = Prefab.LoadRandom("autospawn/" + ResourceFolder, ref seed, GameManager.client);
		if (prefab != null)
		{
			SingletonComponent<CullGrid>.Instance.Add(base.transform.position, this);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	protected void OnDisable()
	{
		if (SingletonComponent<CullGrid>.Instance != null && prefab != null)
		{
			SingletonComponent<CullGrid>.Instance.Remove(base.transform.position, this);
		}
	}

	public void EnterView()
	{
		if (!instance)
		{
			instance = GameManager.client.CreatePrefab(prefab.Name, base.transform);
		}
	}

	public void LeaveView()
	{
		if ((bool)instance)
		{
			UnityEngine.Object.Destroy(instance);
		}
	}
}
