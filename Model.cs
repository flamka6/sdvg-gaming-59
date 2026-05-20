// DecompilerFi decompiler from Assembly-CSharp.dll class: Model
using System;
using System.Linq;
using UnityEngine;

public class Model : MonoBehaviour
{
	public Transform rootBone;

	public Transform headBone;

	public Transform eyeBone;

	internal Transform[] bones;

	internal Animator animator;

	private void Start()
	{
		if (rootBone == null)
		{
			rootBone = base.transform;
		}
		animator = GetComponent<Animator>();
	}

	public Transform[] GetBones()
	{
		if (bones != null)
		{
			return bones;
		}
		bones = rootBone.GetAllChildren().ToArray();
		return bones;
	}

	public Transform FindBone(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return rootBone;
		}
		Transform[] source = GetBones();
		Transform transform = (from x in source
			where x != null
			select x).FirstOrDefault((Transform x) => x.name.Equals(name, StringComparison.InvariantCultureIgnoreCase));
		if ((bool)transform)
		{
			return transform;
		}
		return rootBone;
	}

	public Transform FindClosestBone(Vector3 worldPos)
	{
		Transform[] source = GetBones();
		Transform transform = (from x in source
			where x != null
			orderby Vector3.Distance(x.position, worldPos)
			select x).FirstOrDefault();
		if ((bool)transform)
		{
			return transform;
		}
		return rootBone;
	}

	public void Trigger(string triggerName)
	{
		if (!(animator == null))
		{
			animator.SetTrigger(triggerName);
		}
	}

	public static Transform GetTransform(Transform bone, Vector3 position, BaseEntity entity)
	{
		try
		{
			Model componentInParent = bone.gameObject.GetComponentInParent<Model>();
			if (componentInParent != null)
			{
				return bone;
			}
			if (entity != null)
			{
				if ((bool)entity.model && (bool)entity.model.rootBone)
				{
					return entity.model.FindClosestBone(position);
				}
				return entity.transform;
			}
			return null;
			IL_0075:
			Transform result;
			return result;
		}
		finally
		{
		}
	}
}
