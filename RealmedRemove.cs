// DecompilerFi decompiler from Assembly-CSharp.dll class: RealmedRemove
using UnityEngine;

public class RealmedRemove : MonoBehaviour, IPrefabPreProcess
{
	public GameObject[] removedFromClient;

	public Component[] removedComponentFromClient;

	public GameObject[] removedFromServer;

	public Component[] removedComponentFromServer;

	public void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside)
	{
		if (clientside)
		{
			GameObject[] array = removedFromClient;
			foreach (GameObject obj in array)
			{
				UnityEngine.Object.DestroyImmediate(obj, allowDestroyingAssets: true);
			}
			Component[] array2 = removedComponentFromClient;
			foreach (Component obj2 in array2)
			{
				UnityEngine.Object.DestroyImmediate(obj2, allowDestroyingAssets: true);
			}
		}
		if (serverside)
		{
			GameObject[] array3 = removedFromServer;
			foreach (GameObject obj3 in array3)
			{
				UnityEngine.Object.DestroyImmediate(obj3, allowDestroyingAssets: true);
			}
			Component[] array4 = removedComponentFromServer;
			foreach (Component obj4 in array4)
			{
				UnityEngine.Object.DestroyImmediate(obj4, allowDestroyingAssets: true);
			}
		}
		process.RemoveComponent(this);
	}

	public static void RemoveServerVisuals(BaseEntity obj)
	{
	}
}
