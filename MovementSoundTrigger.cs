// DecompilerFi decompiler from Assembly-CSharp.dll class: MovementSoundTrigger
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MovementSoundTrigger : TriggerBase, IClientComponentEx, ICullable
{
	public SoundDefinition softSound;

	public SoundDefinition medSound;

	public SoundDefinition hardSound;

	public Collider collider;

	private float maxDistance = 50f;

	private float tickRate = 2f;

	private Dictionary<GameObject, Vector3> lastPositionByObject = new Dictionary<GameObject, Vector3>();

	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		BaseEntity baseEntity = obj.ToBaseEntity();
		if (baseEntity == null)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	internal override void OnObjects()
	{
		InvokeRepeating("OnTick", 0f, 1f / tickRate);
	}

	internal override void OnEmpty()
	{
		CancelInvoke("OnTick");
	}

	internal override void OnObjectRemoved(GameObject obj)
	{
		base.OnObjectRemoved(obj);
		lastPositionByObject.Remove(obj);
	}

	internal override void OnObjectAdded(GameObject obj)
	{
		base.OnObjectAdded(obj);
		lastPositionByObject.Add(obj, obj.transform.position);
		PlaySound(obj);
	}

	private void OnTick()
	{
		if (MainCamera.Distance(base.transform.position) > maxDistance)
		{
			return;
		}
		GameObject[] array = contents.ToArray();
		foreach (GameObject gameObject in array)
		{
			if (!(gameObject == null))
			{
				float num = Vector3.Magnitude(lastPositionByObject[gameObject] - gameObject.transform.position);
				if (num > 0.1f)
				{
					PlaySound(gameObject, num);
					lastPositionByObject[gameObject] = gameObject.transform.position;
				}
			}
		}
	}

	protected void OnEnable()
	{
		collider.enabled = false;
		if (SingletonComponent<CullGrid>.Instance != null)
		{
			SingletonComponent<CullGrid>.Instance.Add(base.transform.position, this);
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (SingletonComponent<CullGrid>.Instance != null)
		{
			SingletonComponent<CullGrid>.Instance.Remove(base.transform.position, this);
		}
	}

	public void EnterView()
	{
		collider.enabled = true;
	}

	public void LeaveView()
	{
		collider.enabled = false;
	}

	private void PlaySound(GameObject obj, float speed = 0f)
	{
		if (speed > 2f)
		{
			SoundManager.PlayOneshot(hardSound, obj);
		}
		else if (speed > 1.2f)
		{
			SoundManager.PlayOneshot(medSound, obj);
		}
		else
		{
			SoundManager.PlayOneshot(softSound, obj);
		}
	}

	private void OnValidate()
	{
		if (collider == null)
		{
			UnityEngine.Debug.LogWarning("MovementSoundTrigger without an assigned collider!", base.gameObject);
		}
		if (!collider.isTrigger)
		{
			UnityEngine.Debug.LogWarning("MovementSoundTrigger with a non-trigger collider!", base.gameObject);
		}
	}

	public virtual void PreClientComponentCull(IPrefabProcessor p)
	{
		p.RemoveComponent(collider);
		p.RemoveComponent(this);
		p.NominateForDeletion(base.gameObject);
	}
}
