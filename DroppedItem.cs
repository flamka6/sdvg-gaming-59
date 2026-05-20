// DecompilerFi decompiler from Assembly-CSharp.dll class: DroppedItem
using UnityEngine;

public class DroppedItem : WorldItem
{
	public GameObject itemModel;

	public override void PostInitShared()
	{
		base.PostInitShared();
		if (item != null && item.info.worldModel.gameObject != null)
		{
			itemModel = item.info.worldModel.gameObject;
		}
		if ((bool)itemModel)
		{
			GameObject gameObject = Object.Instantiate(itemModel);
			gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.SetLayerRecursive(base.gameObject.layer);
			float mass = 1f;
			Rigidbody componentInChildren = gameObject.GetComponentInChildren<Rigidbody>();
			if ((bool)componentInChildren)
			{
				mass = componentInChildren.mass;
				UnityEngine.Object.DestroyImmediate(componentInChildren, allowDestroyingAssets: true);
			}
			if (base.isServer)
			{
				Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
				rigidbody.mass = mass;
				rigidbody.interpolation = RigidbodyInterpolation.None;
				rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
			}
		}
	}
}
