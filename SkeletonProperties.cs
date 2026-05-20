// DecompilerFi decompiler from Assembly-CSharp.dll class: SkeletonProperties
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SkeletonProperties : ScriptableObject
{
	[Flags]
	public enum BoneFlags
	{
		IsHead = 0x1
	}

	[Serializable]
	public class BoneProperty
	{
		public GameObject bone;

		public Translate.Phrase name;

		public float damageMultiplier;

		public BoneFlags flags;

		public bool HasFlag(BoneFlags f)
		{
			return (flags & f) == f;
		}
	}

	public GameObject boneReference;

	[BoneProperty]
	public BoneProperty[] bones;

	[NonSerialized]
	private Dictionary<uint, BoneProperty> quickLookup;

	public void OnValidate()
	{
		List<BoneProperty> list = bones.ToList();
		List<Transform> allChildren = boneReference.transform.GetAllChildren();
		using (List<Transform>.Enumerator enumerator = allChildren.GetEnumerator())
		{
			Transform child;
			while (enumerator.MoveNext())
			{
				child = enumerator.Current;
				if (!list.Any((BoneProperty x) => x.bone == child.gameObject))
				{
					list.Add(new BoneProperty
					{
						bone = child.gameObject,
						name = new Translate.Phrase
						{
							token = child.name,
							english = child.name
						},
						damageMultiplier = 1f
					});
				}
			}
		}
		bones = list.ToArray();
	}

	private void BuildDictionary()
	{
		quickLookup = new Dictionary<uint, BoneProperty>();
		BoneProperty[] array = bones;
		foreach (BoneProperty boneProperty in array)
		{
			quickLookup.Add(StringPool.Get(boneProperty.bone.name), boneProperty);
		}
	}

	public BoneProperty FindBone(uint id)
	{
		if (quickLookup == null)
		{
			BuildDictionary();
		}
		BoneProperty value = null;
		if (!quickLookup.TryGetValue(id, out value))
		{
			return null;
		}
		return value;
	}

	public void ScaleDamage(HitInfo info)
	{
		if (info.HitBone == 0)
		{
			return;
		}
		BoneProperty boneProperty = FindBone(info.HitBone);
		if (boneProperty != null)
		{
			info.damageTypes.ScaleAll(boneProperty.damageMultiplier);
			if (ConsoleGlobal.developer > 1)
			{
				UnityEngine.Debug.Log("Scaling for skeleton " + base.name + " bone " + boneProperty.bone.name + " -> " + boneProperty.damageMultiplier);
			}
		}
	}
}
