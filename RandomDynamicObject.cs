// DecompilerFi decompiler from Assembly-CSharp.dll class: RandomDynamicObject
using UnityEngine;

public class RandomDynamicObject : MonoBehaviour, ICullable
{
	public float Probability = 0.5f;

	public GameObject[] Candidates;

	private GameObject instance;

	protected void OnEnable()
	{
		Vector3 position = base.transform.position;
		uint seed = position.Seed();
		if (SeedRandom.Value(ref seed) > Probability || SingletonComponent<CullGrid>.Instance == null)
		{
			for (int i = 0; i < Candidates.Length; i++)
			{
				UnityEngine.Object.Destroy(Candidates[i]);
			}
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		int num = SeedRandom.Range(seed, 0, base.transform.childCount);
		for (int j = 0; j < Candidates.Length; j++)
		{
			GameObject obj = Candidates[j];
			if (j == num)
			{
				instance = obj;
				instance.SetActive(value: false);
			}
			else
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
		if (instance != null)
		{
			SingletonComponent<CullGrid>.Instance.Add(position, this);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	protected void OnDisable()
	{
		if (SingletonComponent<CullGrid>.Instance != null && instance != null)
		{
			SingletonComponent<CullGrid>.Instance.Remove(base.transform.position, this);
		}
	}

	public void EnterView()
	{
		instance.SetActive(value: true);
	}

	public void LeaveView()
	{
		instance.SetActive(value: false);
	}
}
