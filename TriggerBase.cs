// DecompilerFi decompiler from Assembly-CSharp.dll class: TriggerBase
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TriggerBase : MonoBehaviour
{
	public LayerMask interestLayers;

	[NonSerialized]
	public HashSet<GameObject> contents = new HashSet<GameObject>();

	[NonSerialized]
	public HashSet<BaseEntity> entityContents = new HashSet<BaseEntity>();

	internal virtual GameObject InterestedInObject(GameObject obj)
	{
		int num = 1 << obj.layer;
		if ((interestLayers.value & num) != num)
		{
			return null;
		}
		return obj;
	}

	protected virtual void OnDisable()
	{
		GameObject[] array = contents.ToArray();
		foreach (GameObject targetObj in array)
		{
			OnTriggerExit(targetObj);
		}
		contents.Clear();
	}

	internal virtual void OnEntityEnter(BaseEntity ent)
	{
		if (!(ent == null))
		{
			entityContents.Add(ent);
		}
	}

	internal virtual void OnEntityLeave(BaseEntity ent)
	{
		entityContents.Remove(ent);
	}

	internal virtual void OnObjectAdded(GameObject obj)
	{
		if (!(obj == null))
		{
			BaseEntity baseEntity = obj.ToBaseEntity();
			if ((bool)baseEntity)
			{
				OnEntityEnter(baseEntity);
				baseEntity.EnterTrigger(this);
			}
		}
	}

	internal virtual void OnObjectRemoved(GameObject obj)
	{
		if (!(obj == null))
		{
			BaseEntity baseEntity = obj.ToBaseEntity();
			if ((bool)baseEntity)
			{
				OnEntityLeave(baseEntity);
				baseEntity.LeaveTrigger(this);
			}
		}
	}

	internal virtual void OnObjects()
	{
	}

	internal virtual void OnEmpty()
	{
	}

	public void RemoveObject(GameObject obj)
	{
		if (!(obj == null))
		{
			Collider component = obj.GetComponent<Collider>();
			if (!(component == null))
			{
				OnTriggerExit(component);
			}
		}
	}

	public void RemoveEntity(BaseEntity obj)
	{
		OnTriggerExit(obj.gameObject);
	}

	private void OnTriggerEnter(Collider collider)
	{
		if (this == null)
		{
			return;
		}
		if (vis.triggers)
		{
			DDraw.Box(collider.transform.position, 0.2f, Color.green, 5f);
			DDraw.Box(base.transform.position, 0.2f, Color.blue, 5f);
			DDraw.Line(collider.transform.position, base.transform.position, Color.blue, 5f);
		}
		GameObject gameObject = InterestedInObject(collider.gameObject);
		if (!(gameObject == null) && !contents.Contains(gameObject))
		{
			int count = contents.Count;
			contents.Add(gameObject);
			OnObjectAdded(gameObject);
			if (count == 0 && contents.Count == 1)
			{
				OnObjects();
			}
		}
	}

	private void OnTriggerExit(Collider collider)
	{
		if (!(this == null) && !(collider == null))
		{
			if (vis.triggers)
			{
				DDraw.Box(collider.transform.position, 0.2f, Color.red, 5f);
				DDraw.Box(base.transform.position, 0.2f, Color.blue, 5f);
				DDraw.Line(collider.transform.position, base.transform.position, Color.blue, 5f);
			}
			GameObject gameObject = InterestedInObject(collider.gameObject);
			if (!(gameObject == null))
			{
				OnTriggerExit(gameObject);
			}
		}
	}

	private void OnTriggerExit(GameObject targetObj)
	{
		if (contents.Contains(targetObj))
		{
			contents.Remove(targetObj);
			OnObjectRemoved(targetObj);
			if (contents.Count == 0)
			{
				OnEmpty();
			}
		}
	}
}
