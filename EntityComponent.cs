// DecompilerFi decompiler from Assembly-CSharp.dll class: EntityComponent
using System;
using UnityEngine;

public class EntityComponent<T> : EntityComponentBase where T : BaseEntity
{
	[NonSerialized]
	internal T _baseEntity;

	internal T baseEntity
	{
		get
		{
			if ((UnityEngine.Object)_baseEntity == (UnityEngine.Object)null)
			{
				UpdateBaseEntity();
			}
			return _baseEntity;
		}
	}

	public virtual void Awake()
	{
		UpdateBaseEntity();
	}

	protected void UpdateBaseEntity()
	{
		_baseEntity = (base.gameObject.ToBaseEntity() as T);
	}
}
