// DecompilerFi decompiler from Assembly-CSharp.dll class: ConditionalModel
using System;
using System.Collections.Generic;
using UnityEngine;

public class ConditionalModel : PrefabAttribute
{
	[NonSerialized]
	public ModelConditionTest[] conditions;

	[NonSerialized]
	public GameObject templateObject;

	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside);
		conditions = GetComponentsInChildren<ModelConditionTest>(includeInactive: true);
		templateObject = base.gameObject;
		templateObject.SetActive(value: false);
		templateObject.SetHierarchyGroup("Conditional Model Skin Groups", groupActive: false, persistant: true);
	}

	private GameObject Test(GameObject parent)
	{
		ModelConditionTest[] array = conditions;
		foreach (ModelConditionTest modelConditionTest in array)
		{
			if (!modelConditionTest.DoTest(parent))
			{
				return null;
			}
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(templateObject);
		gameObject.transform.SetParent(parent.transform, worldPositionStays: false);
		gameObject.transform.localPosition = templateObject.transform.localPosition;
		gameObject.transform.localRotation = templateObject.transform.localRotation;
		gameObject.SetActive(value: true);
		return gameObject;
	}

	public static GameObject[] Run(GameObject parent, ConditionalModel[] conditionals, GameObject[] createdConditionals)
	{
		if (createdConditionals != null)
		{
			foreach (GameObject obj in createdConditionals)
			{
				UnityEngine.Object.DestroyImmediate(obj, allowDestroyingAssets: true);
			}
		}
		List<GameObject> list = new List<GameObject>();
		foreach (ConditionalModel conditionalModel in conditionals)
		{
			GameObject gameObject = conditionalModel.Test(parent);
			if (!(gameObject == null))
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	protected override Type GetIndexedType()
	{
		return typeof(ConditionalModel);
	}
}
