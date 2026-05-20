// DecompilerFi decompiler from Assembly-CSharp.dll class: Ragdoll
using UnityEngine;

public class Ragdoll : MonoBehaviour
{
	public Transform eyeTransform;

	public Transform centerBone;

	public void Awake()
	{
		RagdollSetup();
		InvokeRepeating("UpdateLODBounds", 2f, UnityEngine.Random.Range(9f, 10f));
	}

	private void RagdollSetup()
	{
		Joint[] componentsInChildren = GetComponentsInChildren<Joint>(includeInactive: true);
		foreach (Joint joint in componentsInChildren)
		{
			joint.enablePreprocessing = false;
		}
		Rigidbody[] componentsInChildren2 = GetComponentsInChildren<Rigidbody>(includeInactive: true);
		foreach (Rigidbody rigidbody in componentsInChildren2)
		{
			rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
			rigidbody.interpolation = RigidbodyInterpolation.Extrapolate;
			rigidbody.mass = 1f;
		}
		Rigidbody[] componentsInChildren3 = GetComponentsInChildren<Rigidbody>(includeInactive: true);
		foreach (Rigidbody rigidbody2 in componentsInChildren3)
		{
			rigidbody2.velocity = Vector3Ex.Range(-1f, 1f) * 0.5f;
			rigidbody2.angularVelocity = Vector3Ex.Range(-1f, 1f) * 2.5f;
		}
	}

	public void CopyBonesFrom(Model model)
	{
		RagdollSetup();
		if (model == null || base.transform == null)
		{
			return;
		}
		Transform[] bones = model.GetBones();
		if (bones.Length == 0)
		{
			return;
		}
		base.transform.position = model.transform.position;
		base.transform.rotation = model.transform.rotation;
		Transform[] array = bones;
		foreach (Transform transform in array)
		{
			if (!(transform == null))
			{
				Transform transform2 = base.transform.FindChildRecursive(transform.name);
				if (!(transform2 == null))
				{
					transform2.position = transform.position;
					transform2.rotation = transform.rotation;
				}
			}
		}
		RagdollInteritable.Inherit(model.gameObject, base.gameObject);
		BroadcastMessage("Rebuild", SendMessageOptions.DontRequireReceiver);
		UpdateLODBounds();
	}

	private void UpdateLODBounds()
	{
		LODGroup component = GetComponent<LODGroup>();
		if ((bool)component)
		{
			component.RecalculateBounds();
		}
		if (!centerBone)
		{
		}
	}
}
