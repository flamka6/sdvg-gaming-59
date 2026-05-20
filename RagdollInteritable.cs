// DecompilerFi decompiler from Assembly-CSharp.dll class: RagdollInteritable
using UnityEngine;

public class RagdollInteritable : MonoBehaviour
{
	public static void Inherit(GameObject from, GameObject to)
	{
		RagdollInteritable[] componentsInChildren = from.GetComponentsInChildren<RagdollInteritable>();
		RagdollInteritable[] array = componentsInChildren;
		foreach (RagdollInteritable ragdollInteritable in array)
		{
			string name = ragdollInteritable.transform.parent.name;
			Transform transform = to.transform.FindChildRecursive(name);
			if (transform != null)
			{
				Vector3 localPosition = ragdollInteritable.transform.localPosition;
				Quaternion localRotation = ragdollInteritable.transform.localRotation;
				ragdollInteritable.transform.parent = transform;
				ragdollInteritable.transform.localPosition = localPosition;
				ragdollInteritable.transform.localRotation = localRotation;
			}
		}
	}
}
