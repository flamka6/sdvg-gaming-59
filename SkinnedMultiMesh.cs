// DecompilerFi decompiler from Assembly-CSharp.dll class: SkinnedMultiMesh
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SkinnedMultiMesh : MonoBehaviour
{
	public bool shadowOnly;

	public List<GameObject> parts;

	public Dictionary<string, Transform> boneDict = new Dictionary<string, Transform>(StringComparer.OrdinalIgnoreCase);

	[NonSerialized]
	public List<GameObject> createdParts = new List<GameObject>();

	[NonSerialized]
	public MaterialPropertyBlock sharedBlockProperty;

	public float skinNumber;

	public float meshNumber;

	internal bool IsVisible = true;

	private void Start()
	{
		RebuildModel();
	}

	public void BuildBoneDictionary(Transform t)
	{
		if (t != base.transform && !boneDict.ContainsKey(t.name))
		{
			boneDict.Add(t.name, t);
		}
		for (int i = 0; i < t.childCount; i++)
		{
			BuildBoneDictionary(t.GetChild(i));
		}
	}

	public void Clear()
	{
		foreach (GameObject createdPart in createdParts)
		{
			UnityEngine.Object.Destroy(createdPart.gameObject);
		}
		createdParts.Clear();
	}

	public void RebuildModel()
	{
		if (boneDict.Count == 0)
		{
			BuildBoneDictionary(base.transform);
		}
		Clear();
		foreach (GameObject part in parts)
		{
			if (!(part == null))
			{
				GameObject gameObject = base.gameObject.InstantiateChild(part);
				gameObject.SetLayerRecursive(base.gameObject.layer);
				PlayerModelSkin component = gameObject.GetComponent<PlayerModelSkin>();
				if ((bool)component)
				{
					component.Setup(skinNumber, meshNumber);
				}
				SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
				SkinnedMeshRenderer[] array = componentsInChildren;
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
				{
					Transform transform = skinnedMeshRenderer.rootBone;
					while (transform.parent != null && transform.parent != gameObject.transform && transform.parent != skinnedMeshRenderer.transform.parent)
					{
						transform = transform.parent;
					}
					RemapBones(skinnedMeshRenderer);
					UnityEngine.Object.Destroy(transform.gameObject);
					DoShadowOverride(skinnedMeshRenderer);
					if (sharedBlockProperty != null)
					{
						skinnedMeshRenderer.SetPropertyBlock(sharedBlockProperty);
					}
				}
				gameObject.SetActive(IsVisible);
				createdParts.Add(gameObject);
			}
		}
		CreateLODGroup();
		Animator component2 = GetComponent<Animator>();
		if (component2 != null && component2.cullingMode == AnimatorCullingMode.CullUpdateTransforms)
		{
			component2.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			component2.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
		}
	}

	private void RemapBones(SkinnedMeshRenderer renderer)
	{
		int num = renderer.bones.Length;
		Transform[] bones = renderer.bones;
		for (int i = 0; i < num; i++)
		{
			bones[i] = FindBone(renderer.bones[i].name);
		}
		renderer.bones = bones;
		renderer.rootBone = FindBone(renderer.rootBone.name);
	}

	public Transform FindBone(string strName)
	{
		if (boneDict.TryGetValue(strName, out Transform value))
		{
			return value;
		}
		UnityEngine.Debug.LogWarning("Couldn't find bone:" + strName, this);
		return base.transform;
	}

	public Transform[] GetBones()
	{
		Transform[] array = new Transform[boneDict.Count];
		int num = 0;
		foreach (KeyValuePair<string, Transform> item in boneDict)
		{
			array[num] = item.Value;
			num++;
		}
		return array;
	}

	internal void DoShadowOverride(SkinnedMeshRenderer renderer)
	{
		if (shadowOnly)
		{
			renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
		}
	}

	public void SetVisible(bool bVisible)
	{
		if (bVisible != IsVisible)
		{
			foreach (GameObject createdPart in createdParts)
			{
				createdPart.SetActive(IsVisible);
			}
		}
	}

	public void CreateLODGroup()
	{
		LODGroup lODGroup = base.gameObject.GetComponent<LODGroup>();
		if (lODGroup == null)
		{
			lODGroup = base.gameObject.AddComponent<LODGroup>();
		}
		LOD[] lODS = new LOD[1];
		LODGroup[] componentsInChildren = GetComponentsInChildren<LODGroup>(includeInactive: true);
		foreach (LODGroup lODGroup2 in componentsInChildren)
		{
			if (!(lODGroup == lODGroup2))
			{
				lODGroup2.SetLODS(lODS);
				UnityEngine.Object.Destroy(lODGroup2);
			}
		}
		Renderer[] componentsInChildren2 = GetComponentsInChildren<Renderer>(includeInactive: true);
		LOD[] array = new LOD[4];
		List<Renderer> list = new List<Renderer>();
		List<Renderer> list2 = new List<Renderer>();
		List<Renderer> list3 = new List<Renderer>();
		List<Renderer> list4 = new List<Renderer>();
		Renderer[] array2 = componentsInChildren2;
		foreach (Renderer renderer in array2)
		{
			string name = renderer.name;
			if (name.EndsWith("0"))
			{
				list.Add(renderer);
			}
			else if (name.EndsWith("1"))
			{
				list2.Add(renderer);
			}
			else if (name.EndsWith("2"))
			{
				list3.Add(renderer);
			}
			else if (name.EndsWith("3"))
			{
				list4.Add(renderer);
			}
		}
		array[0].renderers = list.ToArray();
		array[1].renderers = list2.ToArray();
		array[2].renderers = list3.ToArray();
		array[3].renderers = list4.ToArray();
		array[0].screenRelativeTransitionHeight = 0.3f;
		array[1].screenRelativeTransitionHeight = 0.15f;
		array[2].screenRelativeTransitionHeight = 0.05f;
		array[3].screenRelativeTransitionHeight = 0.005f;
		lODGroup.SetLODS(array);
	}
}
