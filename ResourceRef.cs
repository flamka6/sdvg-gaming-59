// DecompilerFi decompiler from Assembly-CSharp.dll class: ResourceRef
using System;
using UnityEngine;

[Serializable]
public class ResourceRef<T> : ISerializationCallbackReceiver where T : UnityEngine.Object
{
	public T targetObject;

	public string resourcePath;

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}
}
