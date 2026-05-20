// DecompilerFi decompiler from Assembly-CSharp.dll class: SingletonComponent
using UnityEngine;

public abstract class SingletonComponent<T> : MonoBehaviour where T : MonoBehaviour
{
	public static T Instance;

	protected virtual void Awake()
	{
		Instance = GetComponent<T>();
	}
}
