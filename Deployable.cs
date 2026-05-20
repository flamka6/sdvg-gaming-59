// DecompilerFi decompiler from Assembly-CSharp.dll class: Deployable
using UnityEngine;

public class Deployable : BasePrefab
{
	public Mesh guideMesh;

	public bool guideLights = true;

	public bool toSlot;

	public BaseEntity.Slot slot;

	private void OnValidate()
	{
		if (guideMesh == null)
		{
			UnityEngine.Debug.LogWarning("Deployable has missing guideMesh", base.gameObject);
		}
	}
}
