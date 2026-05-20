// DecompilerFi decompiler from Assembly-CSharp.dll class: ItemModWearable
using System;
using System.Linq;
using UnityEngine;

public class ItemModWearable : ItemMod
{
	public GameObjectRef entityPrefab = new GameObjectRef();

	[NonSerialized]
	private GameManifest.PrefabProperties prefabProperties;

	public Wearable targetWearable
	{
		get
		{
			if (entityPrefab.targetObject == null)
			{
				return null;
			}
			return entityPrefab.targetObject.GetComponent<Wearable>();
		}
	}

	public void OnValidate()
	{
		if (entityPrefab.targetObject == null)
		{
			UnityEngine.Debug.LogWarning("ItemModWearable: entityPrefab is null!", base.gameObject);
		}
		if (entityPrefab.targetObject != null && targetWearable == null)
		{
			UnityEngine.Debug.LogWarning("ItemModWearable: entityPrefab doesn't have a Wearable component!", entityPrefab.targetObject);
		}
	}

	public override void ModInit()
	{
		prefabProperties = GameManifest.Get().prefabProperties.FirstOrDefault((GameManifest.PrefabProperties x) => x.name == entityPrefab.resourcePath);
	}

	public void CollectProtection(Item item, ProtectionProperties protection)
	{
		if (prefabProperties != null && prefabProperties.protections != null)
		{
			ProtectionProperties[] protections = prefabProperties.protections;
			foreach (ProtectionProperties other in protections)
			{
				protection.Add(other, item.conditionNormalized);
			}
		}
	}

	public void OnDressModel(Item item, PlayerModel model)
	{
		if (!(entityPrefab.targetObject == null))
		{
			Wearable targetWearable = this.targetWearable;
			model.AddPart(entityPrefab.targetObject);
			if ((targetWearable.removeSkin & Wearable.RemoveSkin.Feet) != 0)
			{
				model.RemovePart("skin_feet");
			}
			if ((targetWearable.removeSkin & Wearable.RemoveSkin.Hands) != 0)
			{
				model.RemovePart("skin_hands");
			}
			if ((targetWearable.removeSkin & Wearable.RemoveSkin.Torso) != 0)
			{
				model.RemovePart("skin_torso");
			}
			if ((targetWearable.removeSkin & Wearable.RemoveSkin.Legs) != 0)
			{
				model.RemovePart("skin_legs");
			}
			if ((targetWearable.removeSkin & Wearable.RemoveSkin.Head) != 0)
			{
				model.RemovePart("skin_head");
			}
		}
	}

	public bool CanExistWith(ItemModWearable wearable)
	{
		if (wearable == null)
		{
			return true;
		}
		Wearable targetWearable = this.targetWearable;
		Wearable targetWearable2 = wearable.targetWearable;
		if ((targetWearable.occupationOver & targetWearable2.occupationOver) != 0)
		{
			return false;
		}
		if ((targetWearable.occupationUnder & targetWearable2.occupationUnder) != 0)
		{
			return false;
		}
		return true;
	}
}
