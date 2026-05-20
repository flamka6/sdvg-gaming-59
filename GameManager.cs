// DecompilerFi decompiler from Assembly-CSharp.dll class: GameManager
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public class GameManager
{
	public static GameManager client = new GameManager(clientside: true, serverside: false);

	internal PrefabPreProcess preProcessed;

	public GameManager(bool clientside, bool serverside)
	{
		preProcessed = new PrefabPreProcess(clientside, serverside);
	}

	public GameObject FindPrefab(string strPrefab)
	{
		GameObject gameObject = preProcessed.Find(strPrefab);
		if (gameObject != null)
		{
			return gameObject;
		}
		gameObject = Resources.Load<GameObject>("Prefabs/" + strPrefab);
		if (gameObject == null)
		{
			return null;
		}
		preProcessed.Process(strPrefab, gameObject);
		return preProcessed.Find(strPrefab);
	}

	public GameObject[] FindPrefabs(string strPrefab, bool useProbabilities = false)
	{
		string[] array = FindPrefabNames(strPrefab, useProbabilities);
		List<GameObject> list = new List<GameObject>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			GameObject gameObject = FindPrefab(text);
			if (gameObject == null)
			{
				UnityEngine.Debug.LogWarning("Couldn't find prefab: " + text + " (FindPrefabs '" + strPrefab + "' )");
			}
			else
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	public string[] FindPrefabNames(string strPrefab, bool useProbabilities = false)
	{
		GameObject[] array = Resources.LoadAll<GameObject>("Prefabs/" + strPrefab);
		List<string> list = new List<string>(array.Length);
		GameObject[] array2 = array;
		foreach (GameObject gameObject in array2)
		{
			string item = strPrefab + "/" + gameObject.name;
			if (!useProbabilities)
			{
				list.Add(item);
				continue;
			}
			PrefabParameters component = gameObject.GetComponent<PrefabParameters>();
			int num = (!component) ? 1 : component.Count;
			for (int j = 0; j < num; j++)
			{
				list.Add(item);
			}
		}
		list.Sort();
		return list.ToArray();
	}

	public GameObject CreatePrefab(string strPrefab, Vector3 pos, Quaternion rot, Vector3 scale, bool active = true)
	{
		GameObject gameObject = FindPrefab(strPrefab);
		if (!gameObject)
		{
			UnityEngine.Debug.LogWarning("Couldn't find prefab \"" + strPrefab + "\"");
			return null;
		}
		GameObject gameObject2 = CreatePrefab(gameObject, pos, rot, scale, active);
		gameObject2.name = strPrefab;
		return gameObject2;
	}

	public GameObject CreatePrefab(string strPrefab, [Optional] Vector3 pos, [Optional] Quaternion rot, bool active = true)
	{
		GameObject gameObject = FindPrefab(strPrefab);
		if (!gameObject)
		{
			UnityEngine.Debug.LogWarning("Couldn't find prefab \"" + strPrefab + "\"");
			return null;
		}
		GameObject gameObject2 = CreatePrefab(gameObject, pos, rot, active);
		gameObject2.name = strPrefab;
		return gameObject2;
	}

	public GameObject CreatePrefab(string strPrefab, Transform parent, bool active = true)
	{
		GameObject gameObject = FindPrefab(strPrefab);
		if (!gameObject)
		{
			UnityEngine.Debug.LogWarning("Couldn't find prefab \"" + strPrefab + "\"");
			return null;
		}
		GameObject gameObject2 = CreatePrefab(gameObject, parent, active);
		gameObject2.name = strPrefab;
		return gameObject2;
	}

	public GameObject CreatePrefab(GameObject prefab, Vector3 pos, Quaternion rot, Vector3 scale, bool active = true)
	{
		GameObject gameObject = Object.Instantiate(prefab, pos, rot) as GameObject;
		gameObject.transform.localScale = scale;
		gameObject.SetActive(active);
		return gameObject;
	}

	public GameObject CreatePrefab(GameObject prefab, [Optional] Vector3 pos, [Optional] Quaternion rot, bool active = true)
	{
		GameObject gameObject = Object.Instantiate(prefab, pos, rot) as GameObject;
		gameObject.SetActive(active);
		return gameObject;
	}

	public GameObject CreatePrefab(GameObject prefab, Transform parent, bool active = true)
	{
		GameObject gameObject = Object.Instantiate(prefab, parent.position, parent.rotation) as GameObject;
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		gameObject.Identity();
		gameObject.SetActive(active);
		return gameObject;
	}

	public BaseEntity CreateEntity(string strPrefab, [Optional] Vector3 pos, [Optional] Quaternion rot, bool startActive = true)
	{
		strPrefab = strPrefab.ToLower();
		GameObject gameObject = CreatePrefab(strPrefab, pos, rot, startActive);
		if (gameObject == null)
		{
			return null;
		}
		BaseEntity component = gameObject.GetComponent<BaseEntity>();
		if (!component)
		{
			UnityEngine.Object.Destroy(gameObject);
			return null;
		}
		return component;
	}

	public BaseEntity CreateEntity(GameObject prefab, [Optional] Vector3 pos, [Optional] Quaternion rot)
	{
		GameObject gameObject = CreatePrefab(prefab, pos, rot);
		if (gameObject == null)
		{
			return null;
		}
		BaseEntity component = gameObject.GetComponent<BaseEntity>();
		if (!component)
		{
			UnityEngine.Debug.LogError("CreateEntity called on a prefab that isn't an entity! " + prefab, prefab);
			UnityEngine.Object.Destroy(gameObject);
			return null;
		}
		return component;
	}

	public static void Warmup()
	{
		client.WarmupInternal();
	}

	private void WarmupInternal()
	{
		IEnumerable<GameManifest.PrefabProperties> enumerable = from x in GameManifest.Get().prefabProperties
			where x.needsWarmup
			select x;
		foreach (GameManifest.PrefabProperties item in enumerable)
		{
			FindPrefab(item.name);
		}
		Resources.UnloadUnusedAssets();
	}
}
