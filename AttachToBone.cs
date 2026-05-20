// DecompilerFi decompiler from Assembly-CSharp.dll class: AttachToBone
using UnityEngine;

[ExecuteInEditMode]
public class AttachToBone : MonoBehaviour
{
	public string boneName;

	public Vector3 localPosition;

	public Vector3 localRotation;

	public bool MoveToPositionOnce;

	private void Start()
	{
	}

	private void OnEnable()
	{
		if (!(base.transform.parent == null))
		{
			Transform transform = base.transform.parent.FindChildRecursive(boneName);
			if ((bool)transform)
			{
				base.transform.parent = transform;
				base.transform.localPosition = localPosition;
				base.transform.localRotation = Quaternion.Euler(localRotation);
			}
			if (MoveToPositionOnce)
			{
				base.transform.parent = null;
			}
		}
	}
}
