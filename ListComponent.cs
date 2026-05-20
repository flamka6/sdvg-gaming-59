// DecompilerFi decompiler from Assembly-CSharp.dll class: ListComponent
using System.Collections.Generic;
using UnityEngine;

public abstract class ListComponent<T> : MonoBehaviour where T : MonoBehaviour
{
	public static List<T> InstanceList = new List<T>();

	protected virtual void OnEnable()
	{
		InstanceList.Add(this as T);
	}

	protected virtual void OnDisable()
	{
		InstanceList.Remove(this as T);
	}
}
