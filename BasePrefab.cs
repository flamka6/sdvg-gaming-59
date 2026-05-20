// DecompilerFi decompiler from Assembly-CSharp.dll class: BasePrefab
using UnityEngine;

public class BasePrefab : MonoBehaviour, IPrefabPreProcess
{
	[HideInInspector]
	public uint prefabID;

	[HideInInspector]
	public bool isClient;

	public bool isServer => !isClient;

	public virtual void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside)
	{
		prefabID = StringPool.Get(name);
		isClient = clientside;
	}
}
