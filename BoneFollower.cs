// DecompilerFi decompiler from Assembly-CSharp.dll class: BoneFollower
using UnityEngine;

public class BoneFollower : MonoBehaviour
{
	public Transform bone;

	public Vector3 offset;

	public Quaternion rotationOffset;

	private void LateUpdate()
	{
		if (!(bone == null))
		{
			base.transform.position = bone.localToWorldMatrix.MultiplyPoint3x4(offset);
			base.transform.rotation = bone.rotation * rotationOffset;
		}
	}
}
