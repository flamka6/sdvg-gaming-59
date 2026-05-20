// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.HeirachyExt
using System;
using System.Collections.Generic;

namespace UnityEngine
{
	public static class HeirachyExt
	{
		public static Dictionary<string, GameObject> rootDict = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);

		public static GameObject GetRoot(string strName, bool groupActive = true, bool persistant = false)
		{
			if (rootDict.TryGetValue(strName, out GameObject value))
			{
				if (value != null)
				{
					return value;
				}
				rootDict.Remove(strName);
			}
			value = new GameObject(strName);
			value.SetActive(groupActive);
			rootDict.Add(strName, value);
			if (persistant)
			{
				Object.DontDestroyOnLoad(value);
			}
			return value;
		}

		public static void SetHierarchyGroup(this GameObject obj, string strRoot, bool groupActive = true, bool persistant = false)
		{
			obj.transform.SetParent(GetRoot(strRoot, groupActive, persistant).transform, worldPositionStays: true);
		}
	}
}
