// DecompilerFi decompiler from Assembly-CSharp.dll class: BaseEntityChild
using UnityEngine;

public class BaseEntityChild : MonoBehaviour, IEntitySource
{
	public BaseEntity parentEntity;

	public virtual BaseEntity GetEntity()
	{
		return parentEntity;
	}

	public static void Setup(GameObject obj, BaseEntity parent)
	{
		BaseEntityChild[] components = obj.GetComponents<BaseEntityChild>();
		BaseEntityChild[] array = components;
		foreach (BaseEntityChild baseEntityChild in array)
		{
			baseEntityChild.parentEntity = parent;
		}
	}
}
