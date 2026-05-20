// DecompilerFi decompiler from Assembly-CSharp.dll class: Prefab
using UnityEngine;

public class Prefab<T> : Prefab where T : Component
{
	public T Component;

	public Prefab(string name, GameObject prefab, T component, GameManager manager, PrefabAttribute.Library attribute)
		: base(name, prefab, manager, attribute)
	{
		Component = component;
	}
}
public class Prefab
{
	public uint ID;

	public string Name;

	public GameObject Object;

	public GameManager Manager;

	public PrefabAttribute.Library Attribute;

	public static PrefabAttribute.Library DefaultAttribute => PrefabAttribute.client;

	public static GameManager DefaultManager => GameManager.client;

	public Prefab(string name, GameObject prefab, GameManager manager, PrefabAttribute.Library attribute)
	{
		ID = StringPool.Get(name);
		Name = name;
		Object = prefab;
		Manager = manager;
		Attribute = attribute;
	}

	public bool ApplyTerrainAnchors(ref Vector3 pos, Quaternion rot, Vector3 scale)
	{
		TerrainAnchor[] anchors = Attribute.FindAll<TerrainAnchor>(ID);
		return Object.transform.ApplyTerrainAnchors(anchors, ref pos, rot, scale);
	}

	public void ApplyTerrainModifiers(Vector3 pos, Quaternion rot, Vector3 scale)
	{
		TerrainModifier[] modifiers = Attribute.FindAll<TerrainModifier>(ID);
		Object.transform.ApplyTerrainModifiers(modifiers, pos, rot, scale);
	}

	public void ApplyDecorComponents(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		DecorComponent[] components = Attribute.FindAll<DecorComponent>(ID);
		Object.transform.ApplyDecorComponents(components, ref pos, ref rot, ref scale);
	}

	public GameObject Spawn(Transform transform)
	{
		return Manager.CreatePrefab(Name, transform);
	}

	public GameObject Spawn(Vector3 pos, Quaternion rot)
	{
		return Manager.CreatePrefab(Name, pos, rot);
	}

	public GameObject Spawn(Vector3 pos, Quaternion rot, Vector3 scale)
	{
		return Manager.CreatePrefab(Name, pos, rot, scale);
	}

	public BaseEntity SpawnEntity(Vector3 pos, Quaternion rot)
	{
		return Manager.CreateEntity(Name, pos, rot);
	}

	public static Prefab[] Load(string folder, GameManager manager = null, PrefabAttribute.Library attribute = null)
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		if (manager == null)
		{
			manager = DefaultManager;
		}
		if (attribute == null)
		{
			attribute = DefaultAttribute;
		}
		string[] array = manager.FindPrefabNames(folder, useProbabilities: true);
		Prefab[] array2 = new Prefab[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			string name = array[i];
			GameObject prefab = manager.FindPrefab(array[i]);
			array2[i] = new Prefab(name, prefab, manager, attribute);
		}
		return array2;
	}

	public static Prefab<T>[] Load<T>(string folder, GameManager manager = null, PrefabAttribute.Library attribute = null) where T : Component
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		if (manager == null)
		{
			manager = DefaultManager;
		}
		if (attribute == null)
		{
			attribute = DefaultAttribute;
		}
		string[] array = manager.FindPrefabNames(folder, useProbabilities: true);
		Prefab<T>[] array2 = new Prefab<T>[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			string name = array[i];
			GameObject gameObject = manager.FindPrefab(array[i]);
			T component = gameObject.GetComponent<T>();
			array2[i] = new Prefab<T>(name, gameObject, component, manager, attribute);
		}
		return array2;
	}

	public static Prefab LoadRandom(string folder, ref uint seed, GameManager manager = null, PrefabAttribute.Library attribute = null)
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		if (manager == null)
		{
			manager = DefaultManager;
		}
		if (attribute == null)
		{
			attribute = DefaultAttribute;
		}
		string[] array = manager.FindPrefabNames(folder, useProbabilities: true);
		if (array.Length == 0)
		{
			return null;
		}
		string text = array[SeedRandom.Range(ref seed, 0, array.Length)];
		GameObject prefab = manager.FindPrefab(text);
		return new Prefab(text, prefab, manager, attribute);
	}

	public static Prefab<T> LoadRandom<T>(string folder, ref uint seed, GameManager manager = null, PrefabAttribute.Library attribute = null) where T : Component
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		if (manager == null)
		{
			manager = DefaultManager;
		}
		if (attribute == null)
		{
			attribute = DefaultAttribute;
		}
		string[] array = manager.FindPrefabNames(folder, useProbabilities: true);
		if (array.Length == 0)
		{
			return null;
		}
		string text = array[SeedRandom.Range(ref seed, 0, array.Length)];
		GameObject gameObject = manager.FindPrefab(text);
		T component = gameObject.GetComponent<T>();
		return new Prefab<T>(text, gameObject, component, manager, attribute);
	}

	public static implicit operator GameObject(Prefab prefab)
	{
		return prefab.Object;
	}
}
